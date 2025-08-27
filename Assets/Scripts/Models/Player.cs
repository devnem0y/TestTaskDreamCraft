using UnityEngine;

public class Player : Unit
{
    [SerializeField] private MovementController _movementController;
    [SerializeField] private ShootController _shootController;
    [SerializeField] private Collider2D _collider;
    [SerializeField] private int _health;
    [SerializeField] private float _speed;

    public void Init()
    {
        SetParameters(_health, 1);
        _movementController.SetBounds(_collider);
        _shootController.OnSelectWeapon += w => SetDamage(w.Damage);
    }
    
    private void Update()
    {
        _shootController.Weapon?.Aiming(transform.position);

        if (Input.GetMouseButtonDown(0)) _shootController.Weapon?.Shoot();
    }

    private void FixedUpdate()
    {
        var moveHorizontal = Input.GetAxisRaw("Horizontal");
        var moveVertical = Input.GetAxisRaw("Vertical");
        
        var movementDirection = new Vector2(moveHorizontal, moveVertical);
        _movementController.Move(movementDirection, _speed);
    }
}
