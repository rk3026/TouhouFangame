using BulletHellGame.DataAccess.DataTransferObjects;
using BulletHellGame.Logic.Managers;
using BulletHellGame.Presentation.Scenes;
using BulletHellGame.Presentation.UI.Menu;
using System.Linq;

public class MainMenuScene : IScene
{
    private SpriteData background;
    private MenuNavigator menuNavigator;
    private List<MenuOption> menuOptions;

    public bool IsOverlay => false;
    public bool IsMenu => true;

    public MainMenuScene()
    {

        // Initialize the menu options with actions and a style
        var style = new MenuOptionStyle1();
        menuOptions = new List<MenuOption>
        {
            new MenuOption("Start Game", () => SceneManager.Instance.AddScene(new CharacterSelectScene()), style),
            new MenuOption("Settings", () => SceneManager.Instance.AddScene(new SettingsScene()), style),
            new MenuOption("Exit", () => ((SceneTree)Engine.GetMainLoop()).Quit(), style)
        };

        // Initialize the menu navigator
        menuNavigator = new MenuNavigator(menuOptions.Count);
    }

    public void Load()
    {
        // Load content
        background = TextureManager.Instance.GetSpriteData("MainMenu");

        BGMManager.Instance.PlayBGM("01. Ghostly Dream ~ Snow or Cherry Petal");
    }

    public void Update(double delta)
    {

        // Update the menu navigator
        menuNavigator.Update(delta);

        if (InputManager.Instance.ActionPressed(GameAction.Select))
        {
            menuOptions[menuNavigator.SelectedIndex].ExecuteAction();
        }
    }

    public void Draw(Canvas canvas)
    {
        // Draw the background
        canvas.Draw(background.Texture, Vector2.Zero, background.Animations.First().Value[0], Colors.White);

        // Draw the menu options using their specific styles
        for (int i = 0; i < menuOptions.Count; i++)
        {
            Vector2 position = new Vector2(100, 100 + i * 40);
            menuOptions[i].Draw(canvas, i, position, menuNavigator.SelectedIndex);
        }
    }
}
