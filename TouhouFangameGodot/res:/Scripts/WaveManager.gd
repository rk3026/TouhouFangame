# WaveManager.gd - Godot Autoload
# Converted from MonoGame WaveManager

extends Node

# Wave management: spawns enemies in patterns
var _current_wave := 0
var _enemies_remaining := 0
var _wave_timer := 0.0
var _spawn_interval := 0.0

func _ready():
    pass

func start_wave(wave_number: int):
    _current_wave = wave_number
    _enemies_remaining = get_wave_enemy_count(wave_number)
    _spawn_interval = get_wave_spawn_interval(wave_number)
    _wave_timer = 0.0
    emit_signal("wave_started", wave_number)

func _process(delta: float):
    if _enemies_remaining > 0:
        _wave_timer += delta
        if _wave_timer >= _spawn_interval:
            spawn_enemy()
            _wave_timer = 0.0
            _enemies_remaining -= 1

func spawn_enemy():
    # Get enemy from PoolManager or create new
    var enemy = PoolManager.get_object("enemy", Vector2(rand_range(-100, 100), -50))
    emit_signal("enemy_spawned", enemy)

func get_wave_enemy_count(wave_number: int) -> int:
    # Original MonoWave data from JSON levels
    var wave_data := load("res://Data/Levels/waves.json")
    return wave_data.get(wave_number, 0).get("count", 10)

func get_wave_spawn_interval(wave_number: int) -> float:
   var wave_data := load("res://Data/Levels/waves.json")
    return wave_data.get(wave_number, 0).get("spawn_interval", 1.0)

func is_wave_active() -> bool:
    return _enemies_remaining > 0

# Signals
signal wave_started(wave_number: int)
signal enemy_spawned(enemy: Node2D)
signal wave_completed
