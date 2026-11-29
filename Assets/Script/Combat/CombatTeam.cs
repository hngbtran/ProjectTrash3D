public enum CombatTeam
{
    Neutral,
    Player,
    Enemy
}

public struct DamageInfo
{
    public DamageInfo(float amount, UnityEngine.GameObject source)
    {
        Amount = amount;
        Source = source;
    }

    public float Amount { get; }
    public UnityEngine.GameObject Source { get; }
}

public interface IDamageable
{
    bool IsAlive { get; }
    CombatTeam Team { get; }
    void TakeDamage(DamageInfo damageInfo);
}
