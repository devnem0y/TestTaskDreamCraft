using UnityEngine;

public class Shotgun : Weapon
{
    public Shotgun(WeaponData weaponData, LineRendererController lineRendererController) : base(weaponData, lineRendererController) { }
    
    public override void Aiming(Vector3 ownerPosition)
    {
        if (Camera.main == null) return;
        
        Target = null;
        var mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        
        Vector2 directionToMouse = (mouseWorldPos - ownerPosition).normalized;
        var angleToMouse = Mathf.Atan2(directionToMouse.y, directionToMouse.x) * Mathf.Rad2Deg;
        var segmentAngle = Data.FanAngle / (Data.RayCount - 1);

        for (var i = 0; i < Data.RayCount; i++)
        {
            var angle = angleToMouse - Data.FanAngle / 2 + i * segmentAngle;
            var rayRotation = Quaternion.Euler(0, 0, angle);
            var hit = Physics2D.Raycast(ownerPosition, rayRotation * Vector2.right, Data.RayLength);

            var direction = rayRotation * Vector2.right;
            var rayEndPoint = ownerPosition + direction * Data.RayLength;
            _lineRendererController.Draw(i, rayEndPoint);

            if (hit.collider != null && Target == null) Target = hit.collider;
        }
    }
}