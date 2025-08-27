using UnityEngine;

[System.Serializable]
public struct WeaponData
{
    [SerializeField] private string name;
    public string Name => name;
    [SerializeField] private int damage;
    public int Damage => damage;
    [SerializeField] private float rayLength;
    public float RayLength => rayLength;
    [SerializeField] private int rayCount;
    public int RayCount => rayCount;
    [SerializeField] private float fanAngle;
    public float FanAngle => fanAngle;
}