using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerCombat : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _damage = 20f;
    [SerializeField, Min(0.1f)] private float _attackRange = 2f;
    [SerializeField, Min(0.1f)] private float _hitRadius = 1.1f;
    [SerializeField, Range(1f, 180f)] private float _attackArc = 110f;
    [SerializeField, Min(0f)] private float _windupDuration = 0.12f;
    [SerializeField, Min(0f)] private float _attackCooldown = 0.45f;
    [SerializeField] private LayerMask _targetLayers = ~0;

    private readonly Collider[] _hitBuffer = new Collider[32];
    private readonly HashSet<Health> _hitTargets = new HashSet<Health>();
    private Health _playerHealth;
    private float _nextAttackTime;
    private bool _isAttacking;

    private void Awake()
    {
        _playerHealth = GetComponent<Health>();
        if (_playerHealth == null)
        {
            Debug.LogError("PlayerCombat requires a Health component on the same GameObject.", this);
        }
    }

    public bool TryAttack(Transform preferredTarget)
    {
        if (_isAttacking || Time.time < _nextAttackTime || _playerHealth == null || !_playerHealth.IsAlive)
        {
            return false;
        }

        _nextAttackTime = Time.time + _attackCooldown;
        StartCoroutine(PerformAttack(preferredTarget));
        return true;
    }

    private IEnumerator PerformAttack(Transform preferredTarget)
    {
        _isAttacking = true;
        if (_windupDuration > 0f)
        {
            yield return new WaitForSeconds(_windupDuration);
        }

        if (_playerHealth.IsAlive)
        {
            Vector3 forward = GetAttackDirection(preferredTarget);
            Vector3 center = transform.position + Vector3.up * 0.8f + forward * (_attackRange * 0.5f);
            ApplyAttack(center, forward);
        }

        _isAttacking = false;
    }

    private Vector3 GetAttackDirection(Transform preferredTarget)
    {
        if (preferredTarget != null)
        {
            Vector3 targetDirection = Vector3.ProjectOnPlane(preferredTarget.position - transform.position, Vector3.up);
            if (targetDirection.sqrMagnitude > 0.0001f &&
                targetDirection.sqrMagnitude <= _attackRange * _attackRange * 2.25f)
            {
                return targetDirection.normalized;
            }
        }

        return Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
    }

    private void ApplyAttack(Vector3 center, Vector3 forward)
    {
        int hitCount = Physics.OverlapSphereNonAlloc(
            center,
            _hitRadius,
            _hitBuffer,
            _targetLayers,
            QueryTriggerInteraction.Ignore);

        Collider[] saturatedResults = hitCount == _hitBuffer.Length
            ? Physics.OverlapSphere(center, _hitRadius, _targetLayers, QueryTriggerInteraction.Ignore)
            : null;
        int resultCount = saturatedResults != null ? saturatedResults.Length : hitCount;
        float minimumDot = Mathf.Cos(_attackArc * 0.5f * Mathf.Deg2Rad);
        _hitTargets.Clear();

        for (int i = 0; i < resultCount; i++)
        {
            Collider hitCollider = saturatedResults != null ? saturatedResults[i] : _hitBuffer[i];
            Health target = hitCollider.GetComponentInParent<Health>();
            if (!IsOpponent(target) || !_hitTargets.Add(target))
            {
                continue;
            }

            Vector3 toTarget = Vector3.ProjectOnPlane(target.transform.position - transform.position, Vector3.up);
            if (toTarget.sqrMagnitude > _attackRange * _attackRange ||
                toTarget.sqrMagnitude <= 0.0001f ||
                Vector3.Dot(forward, toTarget.normalized) < minimumDot)
            {
                continue;
            }

            target.TakeDamage(new DamageInfo(_damage, gameObject));
        }
    }

    private bool IsOpponent(Health target)
    {
        return target != null &&
               target.isActiveAndEnabled &&
               target.IsAlive &&
               target.Team != _playerHealth.Team &&
               target.Team != CombatTeam.Neutral;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.8f + forward * (_attackRange * 0.5f), _hitRadius);
    }
}
