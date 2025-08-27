using System;
using TMPro;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private TMP_Text _lblHealth;

    protected int Damage => _damageHandler.Value;

    private UnitParameter _healthHandler;
    private UnitParameter _damageHandler;
    
    public event Action OnDeath;

    protected void SetParameters(int health, int damage)
    {
        _healthHandler = new UnitParameter(health);
        _damageHandler = new UnitParameter(damage);
        
        SetHealthView(_healthHandler.Value.ToString());
    }

    public void TakeDamage(int damage)
    {
        _healthHandler.Value -= damage;
        SetHealthView(_healthHandler.Value.ToString());

        if (!(_healthHandler.Value <= 0)) return;
        
        SetHealthView("0");
        OnDeath?.Invoke();
        Destroy(gameObject);
    }

    protected void SetDamage(int damage)
    { 
        _damageHandler.Value = damage;
    }

    //TODO: Отображение здоровья сделано таким образому сугобу для упращения, в тз про юайку ничего не сказано. Просто чтобы было видно и понтно попадание.
    private void SetHealthView(string health)
    {
        if (_lblHealth == null) return;
        
        _lblHealth.text = $"{health}";
        if (_healthHandler.Value <= 25) _lblHealth.color = Color.red;
    }
}