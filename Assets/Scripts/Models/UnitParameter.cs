using System;
using UnityEngine;

public class UnitParameter
{
    private int _value;
    
    public int MaxValue { get; }
    
    public int Value { 
        get => _value;
        protected internal set
        {
            _value = Mathf.Clamp(value, 0, MaxValue);
            OnChanged?.Invoke(_value);
        }
    }
    
    public event Action<int> OnChanged;
    
    public UnitParameter(int value)
    {
        MaxValue = value;
        Value = value;
    }
}