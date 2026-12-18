# Godot C# Script template for Godot 4.x - Bullet
// Original MonoGame: Bullet entity + Components (BulletDataLoader, PoolManager)
// Components: SpeedComponent, DespawnComponent

using Godot;

#endregion

/// <summary>
/// Bullet script - converted from MonoGame Bullet entity
</summary>
public partial class Bullet : Area2D
{
    [Serialize]
    private float _speed = 500.0f;

    [Serialize]
    private int _damage = 1;

    [Serialize]
    private float _lifetime = 10.0f;

    [Serialize]
    private int _width = 10;

    [Serialize]
    private int _height = 10;

    // References to managers (Autoload)
    private readonly PoolManager _poolManager = (PoolManager)GetNode("/root/PoolManager");
    private readonly MovementPatternManager _movementManager = (MovementPatternManager)GetNode("/root/MovementPatternManager");
    private readonly TextureManager _textureManager = (TextureManager)GetNode("/root/TextureManager");

    // Bullet state
    private float _spawnTime;
    private bool _isActive = true;

    // Graphics
    private Sprite2D _sprite;

    public override void _Ready()
    {
        // Setup collision
        var collisionShape = new CollisionShape2D();
        var rectShape = new Rect2I(0, 0, _width, _height);
        collisionShape.Shape = rectShape;
        AddChild(collisionShape);

        // Setup sprite
        _sprite = new Sprite2D();
        _sprite.Texture = (Texture2D)_textureManager.GetTexture("Bullet");
        AddChild(_sprite);

        // Subscribe to pool management
        CollideBody += OnCollideBody;

        // Set lifetime timer
        _spawnTime = Engine.GetProcessDeltaTime();
    }

    public override void _Process(float delta)
    {
        if (!_isActive) return;

        // Movement via MovementPatternManager
        var patternData = _movementManager.GetMovementPatternData("bullet_default");
        var direction = _movementManager.GetMovementVector(patternData, _spawnTime);
        var bulletSpeed = _movementManager.GetMovementSpeed(patternData);

        Velocity = direction * bulletSpeed * Delta;

        // Lifetime check
        _spawnTime += Delta;
        if (_spawnTime >= _lifetime)
        {
            QueueFree();
        }

        // Auto-despawn if off-screen
        if (Position.y > 520 || Position.y < -10 || Position.x < -20 || Position.x > 660)
        {
            QueueFree();
        }

        // Update sprite rotation
        if (Velocity.Length() > 0f)
        {
            Rotation = Mathf.Atan2(Velocity.y, Velocity.x);
        }
    }

    public void SetupShot(float bulletSpeed, string pattern)
    {
        // Initialize bullet for shooting
        Velocity = Vector2.Up * bulletSpeed;
        _isActive = true;
        _sprite.Visible = true;
        CollisionShape.Visible = true;
    }

    private void OnCollideBody(CSGL.Core.PhysicsBody2D body)
    {
        if (body.IsInGroup("enemy") && _isActive)
        {
            body.TakeDamage(Damage);
            QueueFree();
        }
    }

    public int Damage => _damage;

    private void OnAreaBodyEntered(CSGL.Core.Area2D area)
    {
        // Handle area entry events
    }
}