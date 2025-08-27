using UnityEngine;

public class Pistol : Weapon
{
    private Vector3 endPoint;

    public Pistol(WeaponData weaponData, LineRendererController lineRendererController) : base(weaponData, lineRendererController) { }
    
    public override void Aiming(Vector3 ownerPosition)
    {
        if (Camera.main == null) return;
        
        Target = null;
        var mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = ownerPosition.z;
        
        Vector2 directionToMouse = (mouseWorldPos - ownerPosition).normalized;
        endPoint = ownerPosition + (Vector3)directionToMouse * Data.RayLength;
        var hit = Physics2D.Raycast(ownerPosition, directionToMouse, Data.RayLength);
        _lineRendererController.Draw(endPoint);
        
        if (hit.collider != null) Target = hit.collider;
    }
}