# InputManager.gd - Godot Autoload
# Converted from MonoGame InputManager

extends Node

# Action definitions (equivalent to MonoGame GameAction enum)
enum Action { MOVE_UP, MOVE_DOWN, MOVE_LEFT, MOVE_RIGHT, SELECT, PAUSE, QUIT }

var _just_pressed := {}
var _just_released := {}
var _state := {}

func _ready():
    pass

func _process(delta):
    # Update input states
    # Reset just-pressed/released each frame
    _just_pressed.clear()
    _just_released.clear()

func action_pressed(action: Action) -> bool:
    return Input.is_action_pressed(action_to_string(action))

func action_just_pressed(action: Action) -> bool:
    var name := action_to_string(action)
    return Input.is_action_just_pressed(name)

func action_just_released(action: Action) -> bool:
    var name := action_to_string(action)
    return Input.is_action_just_released(name)

func get_state(action: Action) -> bool:
    var name := action_to_string(action)
    return _state.get(name, false)

func set_state(action: Action, value: bool):
    var name := action_to_string(action)
    _state[name] = value
    if value:
        _just_pressed[name] = true
    else:
        _just_released[name] = true

func action_to_string(action: Action) -> String:
    match action:
        Action.MOVE_UP: return "ui_up"
        Action.MOVE_DOWN: return "ui_down"
        Action.MOVE_LEFT: return "ui_left"
        Action.MOVE_RIGHT: return "ui_right"
        Action.SELECT: return "ui_accept"
        Action.PAUSE: return "ui_menu"
        Action.QUIT: return "ui_quit"
        default: return "ui_"
