using UnityEngine;

public abstract class Weapon
{
    protected readonly LineRendererController _lineRendererController;
    
    protected WeaponData Data { get; }
    protected Collider2D Target { get; set; }

    protected Weapon(WeaponData weaponData, LineRendererController lineRendererController)
    {
        Data = weaponData;
        
        _lineRendererController = lineRendererController;
        _lineRendererController.Init(Data.RayCount);
    }

    public abstract void Aiming(Vector3 ownerPosition);

    public void Shoot()
    {
        Debug.Log("SHOOT!");
        
        if (Target == null) return;

        if (Target.CompareTag("Enemy"))
        {
            Target.GetComponent<Unit>().TakeDamage(Data.Damage);
        }
    }
}