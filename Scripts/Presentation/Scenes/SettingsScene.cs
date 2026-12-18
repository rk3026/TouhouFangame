using BulletHellGame.Logic.Managers;
using BulletHellGame.Presentation.Scenes;

public class SettingsScene : IScene
{
    private Texture2D whitePixel;
    private int selectedIndex;

    private string[] settingsOptions = {
        "Master Volume: ",
        "Music Volume: ",
        "Sound Effects: ",
        "Debug Mode: ",
        "ShaderConfig",
        "KeyConfig",
        "Back"
    };

    public bool IsOverlay => false;
    public bool IsMenu => true;

    public SettingsScene()
    {
    }

    public void Load()
    {

        whitePixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);

        UpdateMenuText();
    }

    private void UpdateMenuText()
    {
        settingsOptions[0] = $"Master Volume: {Math.Round(SettingsManager.Instance.MasterVolume * 10)}/10";
        settingsOptions[1] = $"Music Volume: {Math.Round(SettingsManager.Instance.MusicVolume * 10)}/10";
        settingsOptions[2] = $"Sound Effects: {Math.Round(SettingsManager.Instance.SFXVolume * 10)}/10";
        settingsOptions[3] = $"Debug Mode: {(SettingsManager.Instance.Debugging ? "ON" : "OFF")}";
    }

    public void Update(double delta)
    {

        if (InputManager.Instance.ActionPressed(GameAction.Pause))
            SceneManager.Instance.RemoveScene();

        // Wrap-around navigation for Up/Down
        if (InputManager.Instance.ActionPressed(GameAction.MenuUp))
        {
            selectedIndex--;
            if (selectedIndex < 0)
                selectedIndex = settingsOptions.Length - 1;
        }
        if (InputManager.Instance.ActionPressed(GameAction.MenuDown))
        {
            selectedIndex++;
            if (selectedIndex >= settingsOptions.Length)
                selectedIndex = 0;
        }

        if (InputManager.Instance.ActionPressed(GameAction.MenuLeft) || InputManager.Instance.ActionPressed(GameAction.MenuRight))
        {
            float step = InputManager.Instance.ActionPressed(GameAction.MenuLeft) ? -0.1f : 0.1f;

            if (selectedIndex == 0) // Master Volume
            {
                SettingsManager.Instance.MasterVolume = Math.Clamp(SettingsManager.Instance.MasterVolume + step, 0f, 1f);
            }
            else if (selectedIndex == 1) // Music Volume
            {
                SettingsManager.Instance.MusicVolume = Math.Clamp(SettingsManager.Instance.MusicVolume + step, 0f, 1f);
            }
            else if (selectedIndex == 2) // SFX Volume
            {
                SettingsManager.Instance.SFXVolume = Math.Clamp(SettingsManager.Instance.SFXVolume + step, 0f, 1f);
            }

            UpdateMenuText();
        }



        if (InputManager.Instance.ActionPressed(GameAction.Select))
        {
            if (selectedIndex == settingsOptions.Length - 1) // Exit
            {
                SceneManager.Instance.RemoveScene();
            }
            else if (selectedIndex == 3) // Toggle Debug Mode
            {
                SettingsManager.Instance.Debugging = !SettingsManager.Instance.Debugging;
                UpdateMenuText();
            }
            else if (selectedIndex == 4) // Toggle Shaders
            {
                SceneManager.Instance.AddScene(new ShaderConfigScene());
            }
            else if (selectedIndex == 5) // Rebind Key
            {
                SceneManager.Instance.AddScene(new KeyConfigScene());
            }
        }
    }

    public void Draw(Canvas canvas)
    {
        canvas.Clear(Colors.Black);

        Vector2 titlePosition = new Vector2(100, 50);
        canvas.DrawString(FontManager.Instance.GetFont("DFPPOPCorn-W12"), "Settings", titlePosition, Colors.Yellow);

        for (int i = 0; i < settingsOptions.Length; i++)
        {
            Vector2 position = new Vector2(100, 150 + i * 40);
            Color textColor = (i == selectedIndex) ? Colors.Red : Colors.White;

            if (i == selectedIndex)
            {
                float time = (float)(Time.GetTicksMsec() / 1000.0);
                float offsetX = (float)Math.Sin(time * 5) * 3;
                float offsetY = (float)Math.Cos(time * 5) * 3;

                var textSize = FontManager.Instance.GetFont("DFPPOPCorn-W12").MeasureString(settingsOptions[i]);
                var boxPosition = position - new Vector2(5, 5) + new Vector2(offsetX, offsetY);
                var boxSize = new Vector2(textSize.X + 10, textSize.Y + 10);

                canvas.Draw(whitePixel, new Rect2I((int)boxPosition.X, (int)boxPosition.Y, (int)boxSize.X, (int)boxSize.Y), Colors.White);
                DrawOutlinedText(canvas, settingsOptions[i], position + new Vector2(offsetX, offsetY), Colors.Black, 2);
            }

            canvas.DrawString(FontManager.Instance.GetFont("DFPPOPCorn-W12"), settingsOptions[i], position, textColor);
        }
    }

    private void DrawOutlinedText(Canvas canvas, string text, Vector2 position, Color outlineColor, int outlineWidth)
    {
        for (int x = -outlineWidth; x <= outlineWidth; x++)
        {
            for (int y = -outlineWidth; y <= outlineWidth; y++)
            {
                if (x == 0 && y == 0) continue;
                canvas.DrawString(FontManager.Instance.GetFont("DFPPOPCorn-W12"), text, position + new Vector2(x, y), outlineColor);
            }
        }
    }
}
