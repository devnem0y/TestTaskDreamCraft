using UnityEngine;

[CreateAssetMenu(fileName = "WeaponStorage", menuName = "Data/Weapon", order = 0)]
public class WeaponStorage : ScriptableObject
{
    [SerializeField] private WeaponData[] _weapons;
    public WeaponData[] Weapons => _weapons;
}
