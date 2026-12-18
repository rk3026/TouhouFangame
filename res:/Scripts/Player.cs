# Godot C# Script template for Godot 4.x
// Reference: Godot.Docs.GDScript.CS for C# API differences
// This file is part of the Godot project - place under res://Scripts/

using Godot;

#region using Statements
using Godot;
#endregion

/// <summary>
/// Base class for all Godot C# scripts.
/// Inherit from this or directly from Godot node types (CharacterBody2D, Node2D, etc.)
/// </summary>
public abstract class GodotScript : Node
{
    // Called when the node enters the scene tree for the first time.
    public virtual void _Ready() { }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public virtual void _Process(float delta) { }

    // Called every physics frame. 'delta' is the elapsed time since the previous physics frame.
    public virtual void _PhysicsProcess(float delta) { }

    // Called when the node is removed from the scene tree.
    public virtual void _ExitTree() { }
}

/// <summary>
/// Example: Player script using C# with Godot 4.x API
/// </summary>
public partial class Player : CharacterBody2D
{
    [Serialize] // Serialized field visible in Godot editor
    private float _speed = 300.0f;

    [Serialize]
    private int _maxHealth = 100;

    [Serialize]
    private int _currentHealth;

    [Serialize]
    private float _moveInput;

    // Jump force
    [Serialize]
    private float _jumpForce = -400.0f;

    // Double jump flag
    private bool _canDoubleJump = true;

    // Get the gravity from the project settings (2D)
    private const float Gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    public override void _Ready()
    {
        // Initialize player state
        _currentHealth = _maxHealth;
    }

    public override void _Process(float delta)
    {
        // Add the gravity vector to velocity
        Velocity += Gravity * Vector2.Down * delta;

        // Get the input direction.
        var inputDir = new Vector2();

        // Read WASD / Arrow keys input
        if (Input.IsActionPressed("ui_right"))
            inputDir.x += 1;
        if (Input.IsActionPressed("ui_left"))
            inputDir.x -= 1;
        if (Input.IsActionPressed("ui_down"))
            inputDir.y += 1;
        if (Input.IsActionPressed("ui_up"))
            inputDir.y -= 1;

        // Set movement direction
        Velocity = inputDir * _speed;

        // Keep the player within the screen bounds
        Position = new Vector2(
            Mathf.Clamp(Position.x, 50, 640 - 50),
            Mathf.Clamp(Position.y, 50, 480 - 50)
        );
    }

    public override void _PhysicsProcess(float delta)
    {
        // Move the body
        MoveAndSlide();
    }

    /// <summary>
    /// Called when the player takes damage.
    /// </summary>
    /// <param name="amount">The amount of damage to take.</param>
    public void TakeDamage(int amount)
    {
        _currentHealth -= amount;
        GD.Print($"Player took {amount} damage. Current health: {_currentHealth}");

        // Visual feedback - flash red
        Modulate = Color.Red;
        CallDeferred("reset_modulate");

        // Play pain sound
        GetNode<AudioPlayer2D>("PainSound").Play();

        // Check if player died
        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void reset_modulate()
    {
        Modulate = Color.White;
    }

    private void Die()
    {
        // Emit signal or change scene
        GetTree().ChangeSceneToFile("res://Scenes/WinScene.tscn"); // Game over scene
    }
}