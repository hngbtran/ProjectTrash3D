using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class EnemyDashAbility : EnemyAbility
{
    [SerializeField, Min(0f)] private float _damage = 15f;
    [SerializeField, Min(0f)] private float _windupDuration = 0.45f;
    [SerializeField, Min(0.1f)] private float _dashSpeed = 8f;
    [SerializeField, Min(0.05f)] private float _dashDuration = 0.3f;
    [SerializeField, Min(0.1f)] private float _hitRadius = 0.9f;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    protected override IEnumerator ExecuteAbility(Transform target)
    {
        if (_windupDuration > 0f)
        {
            yield return new WaitForSeconds(_windupDuration);
        }

        if (target == null)
        {
            yield break;
        }

        Vector3 dashDirection = Vector3.ProjectOnPlane(target.position - _rigidbody.position, Vector3.up).normalized;
        if (dashDirection.sqrMagnitude <= 0.0001f)
        {
            yield break;
        }

        float elapsed = 0f;
        bool hasHitTarget = false;
        while (elapsed < _dashDuration && target != null)
        {
            yield return new WaitForFixedUpdate();

            Vector3 nextPosition = _rigidbody.position + dashDirection * (_dashSpeed * Time.fixedDeltaTime);
            _rigidbody.MovePosition(nextPosition);

            if (!hasHitTarget &&
                Vector3.ProjectOnPlane(target.position - nextPosition, Vector3.up).sqrMagnitude <= _hitRadius * _hitRadius)
            {
                hasHitTarget = TryDamageTarget(target, _damage);
            }

            elapsed += Time.fixedDeltaTime;
        }
    }
}
