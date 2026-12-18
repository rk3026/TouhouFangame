# WinScene.gd - Godot Win/LoseScript
# Converted from MonoGame Win/LoseScene

extends Control

var won := true  # true = win, false = game over
var final_score := 0
var final_bonus := 0

func _ready():
    # Setup win/lose UI
    var label = $ResultLabel
    if won:
        label.text = "You Win!"
    else:
        label.text = "Game Over"

    $FinalScoreLabel.text = "Final Score: " + str(final_score)
    $BonusLabel.text = "Bonus: " + str(final_bonus)

func _unhandled_input(event):
    match event:
        InputEventKey(event.pressed, KEY_ENTER):
            get_tree().change_scene_to_packed("res://Scenes/MainMenu.tscn")
        InputEventKey(event.pressed, KEY_M):
            # Main menu
            get_tree().change_scene_to_packed("res://Scenes/MainMenu.tscn")

func restart_game():
    get_tree().change_scene_to_packed("res://Scenes/MainGame.tscn")

func main_menu():
    get_tree().change_scene_to_packed("res://Scenes/MainMenu.tscn")