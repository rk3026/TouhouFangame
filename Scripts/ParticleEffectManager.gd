# ParticleEffectManager.gd - Godot Autoload
# Converted from MonoGame ParticleEffectManager

extends Node

# Particle effect management
var _active_particles := []
var _particle_scenes := {}

func _ready():
    pass

func register_particle_type(type_name: String, scene_path: String):
    _particle_scenes[type_name] = preload(scene_path)

func emit_particle(type_name: String, position: Vector2, params: Dictionary = {}):
    if _particle_scenes.has(type_name):
        var scene := _particle_scenes[type_name]
        var particle := scene.instance()
        particle.position = position
        # Apply params: speed, direction, lifetime, color, etc.
        if params.has("speed"):
            particle.speed = params["speed"]
        if params.has("lifetime"):
            particle.time_to_live = params["lifetime"]
        if params.has("color"):
            particle.color = params["color"]
        add_child(particle)
        _active_particles.append(particle)

func _process(delta: float):
    # Update and remove expired particles
    var i := 0
    while i < _active_particles.size():
        var particle := _active_particles[i]
        if particle and particle.is_valid():
            particle.update(delta)
            if particle.is_expired():
                particle.free()
                _active_particles.remove_at(i)
            else:
                i += 1
        else:
            _active_particles.remove_at(i)

func clear_particles():
    for particle in _active_particles:
        if particle and particle.is_valid():
            particle.free()
    _active_particles = []
