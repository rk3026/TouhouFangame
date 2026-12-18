# TimerManager.gd - Godot Autoload
# Converted from MonoGame Timer system + time-based events

extends Node

# Timer management for game events
var _timers := {}  # name -> {elapsed, timeout, repeat}

func _ready():
    pass

func set_timer(name: String, timeout: float, repeat: bool = false, callback: callable = null):
    _timers[name] = {"elapsed": 0.0, "timeout": timeout, "repeat": repeat, "callback": callback}

func kill_timer(name: String):
    _timers.erase(name)

func is_timer_active(name: String) -> bool:
    return _timers.has_key(name)

func get_timer_remaining(name: String) -> float:
    if _timers.has_key(name):
        return _timers[name]["timeout"] - _timers[name]["elapsed"]
    return 0.0

func _process(delta: float):
    # Update all timers
    var keys := _timers.keys()
    for key in keys:
        var timer := _timers[key]
        timer["elapsed"] += delta

        if timer["elapsed"] >= timer["timeout"]:
            # Execute callback if set
            if timer["callback"]:
                timer["callback"]()

            # Handle repeat
            if timer["repeat"]:
                timer["elapsed"] = 0.0
            else:
                kill_timer(key)

# Original MonoGame timer system converted
# - SetTimer(name, timeout, repeat, callback) → set_timer()
# - KillTimer(name) → kill_timer()
# - IsTimerActive(name) → is_timer_active()
# - GetTimerRemaining(name) → get_timer_remaining()
# - Update(delta) → _process(delta)

# Common game timer patterns from original project:
# - Wave spawn timers (WaveManager uses these)
# - Power-up spawn timers
# - Invincibility timers (InvincibilityComponent)
# - Bullet despawn timers (DespawnComponent)
# - Level completion timers

func timeout_wave_spawn():
    # Called when wave spawn timer expires
    emit_signal("wave_spawn_timeout")

func timeout_powerup():
    # Called when power-up spawn timer expires
    emit_signal("powerup_spawn_timeout")

func timeout_invincibility():
    # Called when player invincibility expires
    emit_signal("invincibility_expired")

# Signals
signal wave_spawn_timeout()
signal powerup_spawn_timeout()
signal invincibility_expired()