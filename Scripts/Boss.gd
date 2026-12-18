# Boss.gd - Godot BossScript
# Converted from MonoGame BossEntity + Components (BossDataLoader, BossPhaseComponent)

extends Area2D

# Boss components (from MonoGame)
export var health := 1000
export var max_health := 1000
export var speed := 50.0
export var phases := 3
export var points := 500

# References to managers
@onready var _texture_manager = /root/TextureManager
@onready var _pool_manager = /root/PoolManager
@onready var _movement_manager = /root/MovementPatternManager
@onready var _boss_phase_manager = /root/BossPhaseManager  # Would need to create

# Boss state
var _current_phase := 1
var _is_alive := true
var _phase_timer := 0.0

# Graphics
@onready var _sprite := $Sprite

func _ready():
    # Initialize boss
    _is_alive = true
    _current_phase = 1
    _phase_timer = 0.0

    # Setup collision (larger than enemy)
    collision_shape2D = CollisionShape2D.new()
    var circle := CircleShape2D.new()
    circle.radius = 80
    collision_shape2D.shape = circle
    add_child(collision_shape2D)

    # Setup sprite
    _sprite = Sprite.new()
    _sprite.texture = _texture_manager.get_texture("Boss")
    add_child(_sprite)

    # Subscribe to pool return
    connect("freeing", self, "_on_freeing")

    # Play phase music
    _bgm_manager.play("01. Ghostly Dream ~ Snow or Cherry Petal", true)

func _on_freeing():
    if _pool_manager:
        _pool_manager.return_object("boss", self)

func _process(delta):
    if not _is_alive:
        return

    # Phase timer
    _phase_timer += delta

    # Movement
    var pattern_data = _movement_manager.get_movement_pattern_data("boss_default")
    var direction = _movement_manager.get_movement_vector(pattern_data, _phase_timer)
    var boss_speed = _movement_manager.get_movement_speed(pattern_data)

    velocity = direction * boss_speed * delta

    # Phase transitions
    if _phase_timer >= get_phase_duration():
        _current_phase += 1
        if _current_phase > phases:
            # Boss defeated
            die()
        else:
            _phase_timer = 0
            _bgm_manager.stop()
            _bgm_manager.play(get_phase_music(), true)

    # Update sprite
    if velocity.length() > 0:
        _sprite.rotation = atan2(velocity.y, velocity.x)

func get_phase_duration() -> float:
    var phase_data = get_phase_data()
    return phase_data.value("duration", 30.0)

func get_phase_data() -> Dictionary:
    # Get phase data from boss data loader
    var boss_data = _texture_manager.get_sprite_sheet("BossData")
    return boss_data.value("phases", {}).value("phase_1", {})

func get_phase_music() -> String:
    var boss_data = _texture_manager.get_sprite_sheet("BossData")
    return boss_data.value("phase_music", "01. Ghostly Dream ~ Snow or Cherry Petal")

func take_damage(amount):
    health -= amount
    _sfx_manager.play("hit")
    modulate = Color.RED
    invoke("reset_modulate", 0.1)

    if health <= 0:
        die()

func die():
    _is_alive = false
    _pool_manager.return_object("boss", self)
    _sfx_manager.play("boss_death")
    # Drop collectibles
    var loot_type = "power_spark"
    var loot = _pool_manager.get_object("collectible", position)
    if loot.has_method("setup_collectible"):
        loot.setup_collectible(loot_type)
    queue_free()

func _on_body_entered(body):
    if body.is_in_group("player_bullet") and _is_alive:
        take_damage(50)  # Boss takes more damage from player bullets