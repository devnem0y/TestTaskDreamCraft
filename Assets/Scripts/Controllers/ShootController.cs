using System;
using UnityEngine;

public class ShootController : MonoBehaviour
{
    [SerializeField] private WeaponStorage _weaponStorage;
    [SerializeField] private LineRendererController _lineRendererController;
    
    public Weapon Weapon { get; private set; }
    
    public event Action<WeaponData> OnSelectWeapon;
    
    private int _length;
    private int _currentWeaponIndex;

    private void Start()
    {
        _length = _weaponStorage.Weapons.Length;
        SelectWeapon();
    }

    private void Update()
    {
        var scroll = Input.GetAxis("Mouse ScrollWheel");
        
        switch (scroll)
        {
            case > 0f:
                _currentWeaponIndex = (_currentWeaponIndex + 1) % _length;
                SelectWeapon();
                break;
            case < 0f:
                _currentWeaponIndex = (_currentWeaponIndex - 1 + _length) % _length;
                SelectWeapon();
                break;
        }
    }
    
    private void SelectWeapon()
    {
        var selectedWeapon = _weaponStorage.Weapons[_currentWeaponIndex];

        Weapon = selectedWeapon.Name switch
        {
            "Pistol" => new Pistol(selectedWeapon, _lineRendererController),
            "Shotgun" => new Shotgun(selectedWeapon, _lineRendererController),
            _ => Weapon
        };

        OnSelectWeapon?.Invoke(selectedWeapon);
    }
}
