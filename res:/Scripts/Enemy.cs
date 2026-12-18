# Godot C# Script template for Godot 4.x
// Reference: Godot.Docs.GDScript.CS for C# API differences

using Godot;

#endregion

/// <summary>
/// Enemy script - converted from MonoGame Enemy entity
// Original components: HealthComponent, MovementPatternComponent, CollisionStrategyComponent, SpeedComponent, DamageComponent, DespawnComponent
// Original data: GruntDataLoader, EnemyDataLoader
</summary>
public partial class Enemy : CharacterBody2D
{
    [Serialize]
    private float _speed = 100.0f;

    [Serialize]
    private int _health = 50;

    [Serialize]
    private int _points = 100;

    [Serialize]
    private float _collisionRadius = 20.0f;

    [Serialize]
    private float _spawnChance = 1.0f;

    // References to managers (Autoload)
    private readonly TimerManager _timerManager = (TimerManager)GetNode("/root/TimerManager");
    private readonly MovementPatternManager _movementManager = (MovementPatternManager)GetNode("/root/MovementPatternManager");
    private readonly PoolManager _poolManager = (PoolManager)GetNode("/root/PoolManager");

    // Enemy state
    private bool _isAlive = true;
    private Vector2 _initialPosition;

    // Graphics
    [Export] private Sprite2D _sprite;

    public override void _Ready()
    {
        _initialPosition = Position;

        // Setup collision (circle)
        var collisionShape = new CollisionShape2D();
        var circleShape = new CircleShape2D { Radius = _collisionRadius };
        collisionShape.Shape = circleShape;
        AddChild(collisionShape);

        // Setup sprite
        _sprite = new Sprite2D();
        _sprite.Texture = (Texture2D)GetNode("/root/TextureManager").GetTexture("Enemy");
        AddChild(_sprite);

        // Connect to pool management
        CollideBody += OnCollideBody;
    }

    public override void _PhysicsProcess(float delta)
    {
        if (!_isAlive) return;

        // Movement via MovementPatternManager
        var patternData = _movementManager.GetMovementPatternData("basic");
        var direction = _movementManager.GetMovementDirection(patternData);
        var speedVal = _movementManager.GetMovementSpeed(patternData);

        Velocity = direction * speedVal * Delta;

        // Auto-despawn when off-screen
        if (Position.y > 520) // Screen height + buffer
        {
            QueueFree();
        }

        // Update sprite rotation
        if (Velocity.Length() > 0f)
        {
            Rotation = Mathf.Atan2(Velocity.y, Velocity.x);
        }
    }

    private void OnCollideBody(Collider2D body)
    {
        if (body.IsInGroup("bullet") && _isAlive)
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int amount)
    {
        _health -= amount;
        GD.Print($"Enemy took {amount} damage. Health: {_health}");

        // Flash red
        Modulate = Color.Red;
        CallDeferred("flash_reset");

        if (_health <= 0)
        {
            Die();
        }
    }

    private void flash_reset()
    {
        Modulate = Color.White;
    }

    private void Die()
    {
        _isAlive = false;
        _poolManager.ReturnObject("enemy", this);
        GetNode<AudioPlayer2D>("DeathSound").Play();
        QueueFree();
    }
}