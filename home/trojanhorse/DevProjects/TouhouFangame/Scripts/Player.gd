# Player.gd - Godot CharacterScript
# Converted from MonoGame Player entity + Components

extends CharacterBody2D

# Player components (from MonoGame Components)
export var speed := 300.0
export var shot_speed := 500.0
export var shot_cooldown := 0.1
export var bombs := 3
export var power := 1

# Original MonoGame Components converted
# - HealthComponent → health variable
# - PositionComponent → global_position
# - VelocityComponent → velocity
# - ShootingComponent → shoot() function
# - Input handling via InputManager autoload

# References to managers (Autoload)
@onready var _texture_manager = /root/TextureManager
@onready var _sfx_manager = /root/SFXManager
@onready var _bgm_manager = /root/BGMManager

# Player state
var _can_shoot := true
var _is_invincible := false
var _invincible_timer := 0.0

# Graphics
@onready var _sprite := $Sprite

# Input actions (from InputManager)
func _ready():
    # Initialize player
    _can_shoot = true
    _is_invincible = false
    _invincible_timer = 0.0

    # Setup collision shape
    collision_shape2D = CollisionShape2D.new()
    collision_shape2D.shape = Rectangle2D()
    add_child(collision_shape2D)

    # Setup sprite
    _sprite = Sprite.new()
    _sprite.texture = _texture_manager.get_texture("Player")
    add_child(_sprite)

    # Play BGM
    _bgm_manager.play("01. Ghostly Dream ~ Snow or Cherry Petal")

func _process(delta):
    # Movement via InputManager
    var input_dir := Vector2.ZERO

    if Input.is_action_pressed("ui_right"):
        input_dir.x += 1
    if Input.is_action_pressing("ui_left"):
        input_dir.x -= 1
    if Input.is_action_pressing("ui_down"):
        input_dir.y += 1
    if Input.is_action_pressing("ui_up"):
        input_dir.y -= 1

    velocity = input_dir * speed * delta

    # Keep player in screen
    position.x = clamp(position.x, 50, 640 - 50)
    position.y = clamp(position.y, 50, 480 - 50)

    # Invincibility timer
    if _is_invincible:
        _invincible_timer -= delta
        if _invincible_timer <= 0:
            _is_invincible = false
            modulate = Color.WHITE

    # Shooting
    if Input.is_action_just_pressed("ui_accept") and _can_shoot:
        _shoot()
        _can_shoot = false
        invoke("reset_shoot_cooldown", shot_cooldown)

func reset_shoot_cooldown():
    _can_shoot = true

func _shoot():
    # Get shot data from managers
    var shot_data = _texture_manager.get_sprite_sheet("Shots")
    var shot_pattern = "single"  # Would get from current shot type

    # Create bullet via PoolManager
    var bullet = /root/PoolManager.get_object("bullet", position + Vector2(0, -30))

    # Play SFX
    _sfx_manager.play("shot")

    # Apply shot properties
    if bullet.has_method("setup_shot"):
        bullet.setup_shot(shot_speed, shot_pattern)

func take_damage(amount):
    if not _is_invincible:
        health -= amount
        _is_invincible = true
        _invincible_timer = 2.0
        modulate = Color.RED
        _sfx_manager.play("hit")

        if health <= 0:
            die()

func die():
    # Trigger death animation, respawn, or game over
    _bgm_manager.stop()
    get_tree().change_scene_to_packed("res://Scenes/WinScene.tscn")  # Game Over scene

func _on_body_entered(body):
    if body.is_in_group("enemy") and not _is_invincible:
        take_damage(10)