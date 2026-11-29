using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Health), typeof(EnemyMovement))]
public class EnemyController : MonoBehaviour
{
    private enum EnemyState
    {
        Idle,
        Chase,
        Attacking,
        Recovery,
        Dead
    }

    [SerializeField] private Transform _playerTarget;
    [SerializeField, Min(0.1f)] private float _detectionRange = 14f;
    [SerializeField, Min(0.1f)] private float _fallbackAttackDistance = 1.5f;
    [SerializeField, Min(0f)] private float _recoveryDuration = 0.2f;
    [SerializeField, Min(0.1f)] private float _targetRefreshInterval = 1f;

    private Health _health;
    private EnemyMovement _movement;
    private EnemyAbility[] _abilities;
    private EnemyState _state;
    private bool _isActing;
    private bool _reportedMissingPlayer;
    private float _nextTargetSearchTime;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _movement = GetComponent<EnemyMovement>();
        _health.SetTeam(CombatTeam.Enemy);
    }

    private void OnEnable()
    {
        if (_health != null)
        {
            _health.Died += HandleDeath;
        }
    }

    private void Start()
    {
        _abilities = GetComponents<EnemyAbility>();
        if (_abilities.Length == 0)
        {
            Debug.LogWarning("Enemy has no EnemyAbility components and will only chase the player.", this);
        }

        FindPlayerTarget();
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Died -= HandleDeath;
        }
    }

    private void Update()
    {
        if (_health == null || !_health.IsAlive || _state == EnemyState.Dead)
        {
            return;
        }

        if (_playerTarget == null && Time.time >= _nextTargetSearchTime)
        {
            _nextTargetSearchTime = Time.time + _targetRefreshInterval;
            FindPlayerTarget();
        }

        if (!IsPlayerTargetValid())
        {
            _movement.ClearDestination();
            _state = EnemyState.Idle;
            return;
        }

        float distance = Vector3.Distance(transform.position, _playerTarget.position);
        if (distance > _detectionRange)
        {
            _movement.ClearDestination();
            _state = EnemyState.Idle;
            return;
        }

        if (_isActing)
        {
            _movement.SetFacingTarget(_playerTarget);
            return;
        }

        EnemyAbility availableAbility = FindAvailableAbility();
        if (availableAbility != null)
        {
            StartCoroutine(UseAbility(availableAbility));
            return;
        }

        float stoppingDistance = GetPreferredAttackDistance();
        _movement.SetDestination(_playerTarget, stoppingDistance);
        _state = EnemyState.Chase;
    }

    private void FindPlayerTarget()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            _playerTarget = player.transform;
            _reportedMissingPlayer = false;
        }
        else if (!_reportedMissingPlayer)
        {
            Debug.LogWarning("EnemyController cannot find an active PlayerController in the scene.", this);
            _reportedMissingPlayer = true;
        }
    }

    private bool IsPlayerTargetValid()
    {
        if (_playerTarget == null)
        {
            return false;
        }

        Health targetHealth = _playerTarget.GetComponentInParent<Health>();
        return targetHealth != null &&
               targetHealth.isActiveAndEnabled &&
               targetHealth.IsAlive &&
               targetHealth.Team == CombatTeam.Player;
    }

    private EnemyAbility FindAvailableAbility()
    {
        EnemyAbility selected = null;
        for (int i = 0; i < _abilities.Length; i++)
        {
            EnemyAbility candidate = _abilities[i];
            if (candidate == null || !candidate.CanUse(_playerTarget))
            {
                continue;
            }

            if (selected == null || candidate.Priority > selected.Priority)
            {
                selected = candidate;
            }
        }

        return selected;
    }

    private float GetPreferredAttackDistance()
    {
        float preferredDistance = _fallbackAttackDistance;
        for (int i = 0; i < _abilities.Length; i++)
        {
            if (_abilities[i] != null)
            {
                preferredDistance = Mathf.Min(preferredDistance, _abilities[i].Range * 0.8f);
            }
        }

        return Mathf.Max(0.1f, preferredDistance);
    }

    private IEnumerator UseAbility(EnemyAbility ability)
    {
        _isActing = true;
        _state = EnemyState.Attacking;
        _movement.ClearDestination();
        _movement.SetFacingTarget(_playerTarget);

        yield return ability.Use(_playerTarget);

        if (_health.IsAlive)
        {
            _state = EnemyState.Recovery;
            if (_recoveryDuration > 0f)
            {
                yield return new WaitForSeconds(_recoveryDuration);
            }
        }

        _isActing = false;
    }

    private void HandleDeath(Health health)
    {
        _state = EnemyState.Dead;
        _isActing = false;
        _movement.ClearDestination();
        StopAllCoroutines();
    }
}
