using UnityEngine;

[System.Serializable]
public struct EnemyData
{
    [SerializeField] private string _name;
    
    [SerializeField] private int _health;
    public int Health => _health;
    [SerializeField] private int _damage;
    public int Damage => _damage;
    [SerializeField] private float _speed;
    public float Speed => _speed;
    [SerializeField][Range(0.6f, 1.3f)] private float _size;
    public float Size => _size;
    [SerializeField] private Color _color;
    public Color Color => _color;
}