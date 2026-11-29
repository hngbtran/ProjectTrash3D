using UnityEngine;

[DisallowMultipleComponent]
public sealed class TargetingComponent : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float _targetRadius = 8f;
    [SerializeField, Min(0.02f)] private float _refreshInterval = 0.15f;
    [SerializeField, Range(0.5f, 1f)] private float _switchDistanceRatio = 0.8f;
    [SerializeField] private LayerMask _targetLayers = ~0;

    private readonly Collider[] _colliderBuffer = new Collider[32];
    private Health _currentTarget;
    private Health _ownerHealth;
    private float _nextSearchTime;

    public Transform CurrentTarget => IsValidTarget(_currentTarget) ? _currentTarget.transform : null;

    private void Awake()
    {
        _ownerHealth = GetComponent<Health>();
        if (_ownerHealth == null)
        {
            Debug.LogError("TargetingComponent requires a Health component on the same GameObject.", this);
        }
    }

    private void Update()
    {
        if (Time.time < _nextSearchTime)
        {
            return;
        }

        _nextSearchTime = Time.time + _refreshInterval;
        RefreshTarget();
    }

    private void RefreshTarget()
    {
        int colliderCount = Physics.OverlapSphereNonAlloc(
            transform.position,
            _targetRadius,
            _colliderBuffer,
            _targetLayers,
            QueryTriggerInteraction.Ignore);

        Collider[] colliders = colliderCount == _colliderBuffer.Length
            ? Physics.OverlapSphere(
                transform.position,
                _targetRadius,
                _targetLayers,
                QueryTriggerInteraction.Ignore)
            : null;

        int resultCount = colliders != null ? colliders.Length : colliderCount;
        Health closestTarget = null;
        float closestDistanceSquared = float.MaxValue;

        for (int i = 0; i < resultCount; i++)
        {
            Collider candidateCollider = colliders != null ? colliders[i] : _colliderBuffer[i];
            Health candidate = candidateCollider.GetComponentInParent<Health>();
            if (!IsValidTarget(candidate))
            {
                continue;
            }

            float distanceSquared = (candidate.transform.position - transform.position).sqrMagnitude;
            if (distanceSquared < closestDistanceSquared)
            {
                closestDistanceSquared = distanceSquared;
                closestTarget = candidate;
            }
        }

        if (!IsValidTarget(_currentTarget))
        {
            _currentTarget = closestTarget;
            return;
        }

        float currentDistanceSquared = (_currentTarget.transform.position - transform.position).sqrMagnitude;
        float switchThreshold = currentDistanceSquared * _switchDistanceRatio * _switchDistanceRatio;
        if (closestTarget != null && closestTarget != _currentTarget && closestDistanceSquared < switchThreshold)
        {
            _currentTarget = closestTarget;
        }
    }

    private bool IsValidTarget(Health candidate)
    {
        if (candidate == null || !candidate.isActiveAndEnabled || !candidate.IsAlive)
        {
            return false;
        }

        if (_ownerHealth == null || candidate == _ownerHealth || candidate.Team == _ownerHealth.Team)
        {
            return false;
        }

        if (candidate.Team == CombatTeam.Neutral)
        {
            return false;
        }

        return (candidate.transform.position - transform.position).sqrMagnitude <= _targetRadius * _targetRadius;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _targetRadius);
    }
}
