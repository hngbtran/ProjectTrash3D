using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private CombatTeam _team = CombatTeam.Neutral;
    [SerializeField, Min(1f)] private float _maximumHealth = 100f;
    [SerializeField, Min(0f)] private float _startingHealth = 100f;

    private float _currentHealth;
    private bool _initialized;

    public event Action<Health> Died;

    public CombatTeam Team => _team;
    public bool IsAlive => _initialized && _currentHealth > 0f;
    public float CurrentHealth => _currentHealth;
    public float MaximumHealth => _maximumHealth;

    private void Awake()
    {
        _maximumHealth = Mathf.Max(1f, _maximumHealth);
        _currentHealth = Mathf.Clamp(_startingHealth, 0f, _maximumHealth);
        _initialized = true;

        if (_currentHealth <= 0f)
        {
            Died?.Invoke(this);
        }
    }

    public void SetTeam(CombatTeam team)
    {
        _team = team;
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        if (!IsAlive || damageInfo.Amount <= 0f)
        {
            return;
        }

        _currentHealth = Mathf.Max(0f, _currentHealth - damageInfo.Amount);
        if (_currentHealth == 0f)
        {
            Died?.Invoke(this);
        }
    }

    public void Heal(float amount)
    {
        if (!IsAlive || amount <= 0f)
        {
            return;
        }

        _currentHealth = Mathf.Min(_maximumHealth, _currentHealth + amount);
    }

    private void OnValidate()
    {
        _maximumHealth = Mathf.Max(1f, _maximumHealth);
        _startingHealth = Mathf.Clamp(_startingHealth, 0f, _maximumHealth);
    }
}
