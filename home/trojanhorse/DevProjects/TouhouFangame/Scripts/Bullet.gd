# Bullet.gd - Godot BulletScript
# Converted from MonoGame Bullet entity + Components (BulletDataLoader, PoolManager)

extends Area2D

# Bullet components (from MonoGame)
export var speed := 500.0
export var damage := 1
export var lifetime := 10.0
export var width := 10
export var height := 10

# References to managers
@onready var _pool_manager = /root/PoolManager
@onready var _texture_manager = /root/TextureManager
@onready var _movement_manager = /root/MovementPatternManager

# Bullet state
var _spawn_time := 0.0
var _is_active := true

# Graphics
@onready var _sprite := $Sprite

func _ready():
    # Setup collision
    collision_shape2D = CollisionShape2D.new()
    var rect := Rectangle2D()
    rect.size = Vector2(width, height)
    collision_shape2D.shape = rect
    add_child(collision_shape2D)

    # Setup sprite
    _sprite = Sprite.new()
    _sprite.texture = _texture_manager.get_texture("Bullet")
    add_child(_sprite)

    # Subscribe to pool management
    connect("freeing", self, "_on_freeing")

    # Set lifetime timer
    _spawn_time = get_tree().root.TimerManager.get_timer_remaining("bullet_lifetime") || 0

func _on_freeing():
    _pool_manager.return_object("bullet", self)

func _process(delta):
    if not _is_active:
        return

    # Movement via MovementPatternManager
    var pattern_data = _movement_manager.get_movement_pattern_data("bullet_default")
    var direction = _movement_manager.get_movement_vector(pattern_data, _spawn_time)
    var bullet_speed = _movement_manager.get_movement_speed(pattern_data)

    velocity = direction * bullet_speed * delta

    # Lifetime check
    _spawn_time += delta
    if _spawn_time >= lifetime:
        queue_free()

    # Auto-despawn if off-screen
    if position.y > 520 or position.y < -10 or position.x < -20 or position.x > 660:
        queue_free()

    # Update sprite rotation
    if velocity.length() > 0:
        _sprite.rotation = atan2(velocity.y, velocity.x)

func setup_shot(bullet_speed: float, pattern: String):
    # Initialize bullet for shooting
    velocity = Vector2.UP * bullet_speed
    _is_active = true
    _spawn_time = 0.0
    _sprite.visible = true
    collision_shape2D.visible = true

func take_damage(amount):
    # Bullets don't typically take damage, but interface consistency
    pass

func _on_body_entered(body):
    if body.is_in_group("enemy") and _is_active:
        body.take_damage(damage)
        queue_free()