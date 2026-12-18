# Godot C# Script template for Godot 4.x
// Reference: Godot.Docs.GDScript.CS for C# API differences

using Godot;

#endregion

/// <summary>
/// Main Menu scene logic - converted from MonoGame MainMenuScene
// Menu options: Start Game, Settings, Exit
</summary>
public partial class MainMenu : Control
{
    [Serialize]
    private enum MenuOption { START, SETTINGS, EXIT }

    private MenuOption _selected = MenuOption.START;
    private Label _titleLabel;
    private VBoxContainer _menuContainer;

    public override void _Ready()
    {
        // Initialize UI
        _titleLabel = GetNode<Label>("TitleLabel");
        _menuContainer = GetNode<VBoxContainer>("MenuContainer");

        UpdateMenuSelection(_selected);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsPressed())
        {
            var keyEvent = @event as InputEventKey;
            if (keyEvent == null) return;

            switch (keyEvent.Keycode)
            {
                case Key.Up:
                    _selected = (MenuOption)(((int)_selected - 1 + 3) % 3);
                    UpdateMenuSelection(_selected);
                    break;

                case Key.Down:
                    _selected = (MenuOption)(((int)_selected + 1) % 3);
                    UpdateMenuSelection(_selected);
                    break;

                case Key.Enter:
                    switch (_selected)
                    {
                        case MenuOption.START:
                            GetTree().ChangeSceneToFile("res://Scenes/MainGame.tscn");
                            break;
                        case MenuOption.SETTINGS:
                            GetTree().ChangeSceneToFile("res://Scenes/Settings.tscn");
                            break;
                        case MenuOption.EXIT:
                            GetTree().Quit();
                            break;
                    }
                    break;
            }
        }
    }

    private void UpdateMenuSelection(MenuOption idx)
    {
        switch (idx)
        {
            case MenuOption.START:
                GetNode<Button>("StartButton").AddThemeColorOverride("font_color", Colors.Yellow);
                GetNode<Button>("SettingsButton").AddThemeColorOverride("font_color", Colors.White);
                GetNode<Button>("ExitButton").AddThemeColorOverride("font_color", Colors.White);
                break;

            case MenuOption.SETTINGS:
                GetNode<Button>("StartButton").AddThemeColorOverride("font_color", Colors.White);
                GetNode<Button>("SettingsButton").AddThemeColorOverride("font_color", Colors.Yellow);
                GetNode<Button>("ExitButton").AddThemeColorOverride("font_color", Colors.White);
                break;

            case MenuOption.EXIT:
                GetNode<Button>("StartButton").AddThemeColorOverride("font_color", Colors.White);
                GetNode<Button>("SettingsButton").AddThemeColorOverride("font_color", Colors.White);
                GetNode<Button>("ExitButton").AddThemeColorOverride("font_color", Colors.Yellow);
                break;
        }
    }
}