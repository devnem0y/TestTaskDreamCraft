using UnityEngine;

public sealed class MovementController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    
    private Vector2 _minBounds;
    private Vector2 _maxBounds;
    private bool _movingInBorders;
    
    public void Move(Vector2 direction, float speed)
    {
        var newPosition = _rb.position + direction * (speed * Time.fixedDeltaTime);

        if (_movingInBorders)
        {
            newPosition.x = Mathf.Clamp(newPosition.x, _minBounds.x, _maxBounds.x);
            newPosition.y = Mathf.Clamp(newPosition.y, _minBounds.y, _maxBounds.y);
        }
        
        _rb.MovePosition(newPosition);
    }
    
    public void SetBounds(Collider2D ownerCollider)
    {
        if (Camera.main == null) return;
        
        _movingInBorders = true;
        
        var objectBounds = ownerCollider.bounds;
        var objectWidth = objectBounds.size.x / 2;
        var objectHeight = objectBounds.size.y / 2;
        
        _minBounds = Camera.main.ViewportToWorldPoint(new Vector2(0, 0)) + new Vector3(objectWidth, objectHeight, 0);
        _maxBounds = Camera.main.ViewportToWorldPoint(new Vector2(1, 1)) - new Vector3(objectWidth, objectHeight, 0);
    }
}
