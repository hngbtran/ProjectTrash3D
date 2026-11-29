using System.Collections;
using UnityEngine;

public sealed class EnemyMeleeAbility : EnemyAbility
{
    [SerializeField, Min(0f)] private float _damage = 10f;
    [SerializeField, Min(0f)] private float _windupDuration = 0.35f;
    [SerializeField, Range(1f, 180f)] private float _attackArc = 100f;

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

        Vector3 toTarget = Vector3.ProjectOnPlane(target.position - transform.position, Vector3.up);
        if (toTarget.sqrMagnitude > Range * Range || toTarget.sqrMagnitude <= 0.0001f)
        {
            yield break;
        }

        float minimumDot = Mathf.Cos(_attackArc * 0.5f * Mathf.Deg2Rad);
        if (Vector3.Dot(transform.forward, toTarget.normalized) >= minimumDot)
        {
            TryDamageTarget(target, _damage);
        }
    }
}
