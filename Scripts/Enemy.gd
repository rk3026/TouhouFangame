# Enemy.gd - Godot EnemyScript
# Converted from MonoGame Enemy entity + Components (GruntDataLoader, EnemyDataLoader)

extends Area2D

# Enemy components (from MonoGame)
export var health := 50
export var speed := 100.0
export var points := 100
export var collision_radius := 20.0

# References to managers
@onready var _texture_manager = /root/TextureManager
@onready var _pool_manager = /root/PoolManager
@onready var _movement_manager = /root/MovementPatternManager

# Enemy state
var _initial_position := Vector2.ZERO
var _target_position := Vector2.ZERO
var _is_alive := true

# Graphics
@onready var _sprite := $Sprite

# Original MonoGame EnemyComponents converted
# - HealthComponent → health variable
# - MovementPatternComponent → _movement_manager + _process
# - CollisionStrategyComponent → collision detection
# - SpeedComponent → speed variable
# - DamageComponent → take_damage function
# - DespawnComponent → cleanup when off-screen

func _ready():
    # Initialize enemy
    _is_alive = true
    _initial_position = position

    # Setup collision
    collision_shape2D = CollisionShape2D.new()
    var circle := CircleShape2D.new()
    circle.radius = collision_radius
    collision_shape2D.shape = circle
    add_child(collision_shape2D)

    # Setup sprite
    _sprite = Sprite.new()
    _sprite.texture = _texture_manager.get_texture("Enemy")
    add_child(_sprite)

    # Subscribe to pool return on free
    connect("freeing", self, "_on_freeing")

func _on_freeing():
    # Return enemy to pool
    if _pool_manager:
        _pool_manager.return_object("enemy", self)

func _process(delta):
    if not _is_alive:
        return

    # Movement via MovementPatternManager
    var pattern_data = _movement_manager.get_movement_pattern_data("basic")
    var direction = _movement_manager.get_movement_direction(pattern_data)
    var speed_val = _movement_manager.get_movement_speed(pattern_data)

    velocity = direction * speed_val * delta

    # Auto-despawn when off-screen
    if position.y > 520:  # Above screen
        queue_free()

    # Update sprite rotation
    if velocity.length() > 0:
        _sprite.rotation = atan2(velocity.y, velocity.x)

func take_damage(amount):
    health -= amount
    _sfx_manager.play("hit")

    # Flash red on hit
    modulate = Color.RED
    invoke("reset_modulate", 0.1)

    if health <= 0:
        die()

func die():
    _is_alive = false
    _pool_manager.return_object("enemy", self)
    _sfx_manager.play("enemy_death")
    queue_free()

func _on_body_entered(body):
    # Bullet collision via CollisionStrategyManager
    if body.is_in_group("bullet") and _is_alive:
        take_damage(10)  # Default damage