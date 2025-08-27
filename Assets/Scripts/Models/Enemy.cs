using Unity.VisualScripting;
using UnityEngine;

public class Enemy : Unit
{
    [SerializeField] private MovementController _movementController;
    
    private float _speed;

    public void Init(int health, int damage, float speed, float size, Color color)
    {
        _speed = speed;
        SetParameters(health, damage);
        GetComponent<SpriteRenderer>().color = color;
        transform.localScale = new Vector3(size, size, 1);
        this.AddComponent<CircleCollider2D>().isTrigger = true;
    }

    private void FixedUpdate()
    {
        Move(PlayerPositionProvider.Get);
    }

    private void Move(Vector2 targetPosition)
    {
        var direction = (targetPosition - (Vector2)transform.position).normalized;
        _movementController.Move(direction, _speed);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        
        other.gameObject.GetComponent<Unit>().TakeDamage(Damage);
        Destroy(gameObject);
    }
}
