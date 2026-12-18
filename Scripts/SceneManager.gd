# SceneManager.gd - Godot Autoload
# Converted from MonoGame SceneManager + Scene switching

extends Node

# Scene management: handles scene transitions and scene registry
# Original MonoGame: SceneManager.Instance.AddScene(), SceneManager.Instance.Update(),
# SceneManager.Instance.Draw(), SceneManager.Instance.CurrentScene

var _scene_registry := {}  # name -> PackedScene
var _current_scene := null
var _scene_instances := {}  # name -> Node

func _ready():
    pass

func register_scene(scene_name: String, scene_scene: PackedScene):
    _scene_registry[scene_name] = scene_scene

func change_to_scene(scene_name: String):
    # Get scene from registry
    var scene := _scene_registry.get(scene_name, null)
    if scene:
        # Free current scene if exists
        if _current_scene and _scene_instances.get(scene_name):
            _scene_instances[scene_name].free()

        # Instantiate new scene
        var new_instance := scene.instance()
        add_child(new_instance)
        _current_scene = new_instance
        _scene_instances[scene_name] = new_instance

        # Signal scene change
        emit_signal("scene_changed", scene_name)

    return scene

func get_current_scene() -> Node:
    return _current_scene

func get_scene_instance(scene_name: String) -> Node:
    return _scene_instances.get(scene_name, null)

func has_scene(scene_name: String) -> bool:
    return _scene_registry.has_key(scene_name)

# Original MonoGame SceneManager methods converted
# - RegisterScene(name, scene) → register_scene()
# - AddScene(name, scene) → register_scene() (same pattern)
# - GoToScene(name) → change_to_scene()
# - GetCurrentScene() → get_current_scene()
# - IsSceneRegistered(name) → has_scene()
# - GetScene(name) → get_scene_instance()

func update(delta: float):
    # Update current scene if exists
    if _current_scene:
        # Call _process on the scene instance
        if _current_scene.has_method("_process"):
            _current_scene._process(delta)
        if _current_scene.has_method("_physics_process"):
            _current_scene._physics_process(delta)

func render(delta: float):
    # Draw current scene if exists
    if _current_scene:
        if _current_scene.has_method("_draw"):
            # Godot uses _draw() for CanvasItem rendering
            _current_scene._draw()

# Signals
signal scene_changed(old_scene: String, new_scene: String)
signal scene_loaded(scene_name: String)

func _notification(what: int):
    # Handle engine notifications
    match what:
        NOTIFICATION_POSTPREprocess:
            update(_process(delta=0.016))
        NOTIFICATION_DRAW:
            render(_process(delta=0.016))