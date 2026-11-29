using System.Collections;
using UnityEngine;

public abstract class EnemyAbility : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float _range = 2f;
    [SerializeField, Min(0f)] private float _cooldown = 1.2f;
    [SerializeField] private int _priority;

    private float _nextReadyTime;

    public float Range => _range;
    public int Priority => _priority;

    public bool CanUse(Transform target)
    {
        if (target == null || Time.time < _nextReadyTime)
        {
            return false;
        }

        Health owner = GetComponentInParent<Health>();
        Health targetHealth = target.GetComponentInParent<Health>();
        if (owner == null || !owner.IsAlive || targetHealth == null || !targetHealth.IsAlive ||
            owner.Team == targetHealth.Team || targetHealth.Team == CombatTeam.Neutral)
        {
            return false;
        }

        return (target.position - transform.position).sqrMagnitude <= _range * _range;
    }

    public IEnumerator Use(Transform target)
    {
        if (!CanUse(target))
        {
            yield break;
        }

        _nextReadyTime = Time.time + _cooldown;
        yield return ExecuteAbility(target);
    }

    protected bool TryDamageTarget(Transform target, float damage)
    {
        if (target == null || damage <= 0f)
        {
            return false;
        }

        Health owner = GetComponentInParent<Health>();
        Health targetHealth = target.GetComponentInParent<Health>();
        if (owner == null || !owner.IsAlive || targetHealth == null || !targetHealth.IsAlive ||
            owner.Team == targetHealth.Team || targetHealth.Team == CombatTeam.Neutral)
        {
            return false;
        }

        targetHealth.TakeDamage(new DamageInfo(damage, owner.gameObject));
        return true;
    }

    protected abstract IEnumerator ExecuteAbility(Transform target);

    private void OnValidate()
    {
        _range = Mathf.Max(0.1f, _range);
        _cooldown = Mathf.Max(0f, _cooldown);
    }
}
