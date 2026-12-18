using BulletHellGame.Logic.Managers;
using System.Linq;

namespace BulletHellGame.Presentation.Scenes
{
    public class KeyConfigScene : IScene
    {
        private bool _waitingForKey;
        private bool _waitingForKeyRelease;
        private int _selectedIndex;
        private string[] actions;
        private GameFont font;
        private Texture2D whitePixel;

        public bool IsOverlay => false;
        public bool IsMenu => true;

        public KeyConfigScene()
        {
            actions = Enum.GetNames(typeof(GameAction)) // buttons for each control ("Left", "Down", "Pause", etc.)
                .Append("Reset to Defaults")            // Reset the key bindings
                .Append("Back")                         // Go back to previous scene
                .ToArray();
        }

        public void Load()
        {
            whitePixel = TextureManager.Instance.GetPixelTexture(Colors.White, 1, 1);
            font = FontManager.Instance.GetFont("DFPPOPCorn-W12");
        }

        public void Update(double delta)
        {
            InputManager.Instance.Update();

            if (!_waitingForKey)
            {
                if (InputManager.Instance.ActionPressed(GameAction.MenuUp))
                {
                    _selectedIndex--;
                    if (_selectedIndex < 0)
                        _selectedIndex = actions.Length - 1;
                }
                if (InputManager.Instance.ActionPressed(GameAction.MenuDown))
                {
                    _selectedIndex++;
                    if (_selectedIndex >= actions.Length)
                        _selectedIndex = 0;
                }

                if (InputManager.Instance.ActionPressed(GameAction.Pause))
                    SceneManager.Instance.RemoveScene();

                if (InputManager.Instance.ActionPressed(GameAction.Select))
                {
                    if (_selectedIndex == actions.Length - 2) // Reset to Defaults
                    {
                        InputManager.Instance.KeybindManager.ResetToDefaults();
                    }
                    else if (_selectedIndex == actions.Length - 1) // Back
                    {
                        SceneManager.Instance.RemoveScene();
                    }
                    else
                    {
                        _waitingForKey = true;
                        _waitingForKeyRelease = true; // Wait for all keys to be release
                    }
                }
            }

            if (_waitingForKey)
            {
                Key[] pressedKeys = InputManager.Instance.GetPressedKeys();

                if (_waitingForKeyRelease)
                {
                    if (pressedKeys.Length == 0)
                    {
                        _waitingForKeyRelease = false;
                    }
                }
                else
                {
                    // Only accept new key presses now that all keys were released
                    if (pressedKeys.Length > 0)
                    {
                        Key newKey = pressedKeys[0];

                        if (Enum.TryParse(actions[_selectedIndex], out GameAction gameAction))
                        {
                            InputManager.Instance.RebindKey(gameAction, newKey);
                        }

                        _waitingForKey = false;
                    }
                }
            }
        }


        public void Draw(Canvas canvas)
        {
            canvas.Clear(Colors.Black);
            Vector2 position = new Vector2(100, 25);
            canvas.DrawString(font, "Rebind Key", position, Colors.Yellow);

            for (int i = 0; i < actions.Length; i++)
            {
                bool isSelected = i == _selectedIndex;
                Color color = isSelected ? Colors.Red : Colors.White;

                if (i == actions.Length - 2)
                {
                    canvas.DrawString(font, actions[i], new Vector2(100, 75 + i * 25), color);
                }
                else if (i == actions.Length - 1)
                {
                    canvas.DrawString(font, actions[i], new Vector2(100, 75 + i * 25), color);
                }
                else if (Enum.TryParse(actions[i], out GameAction gameAction))
                {
                    string keyText = InputManager.Instance.KeybindManager.Keybindings.ContainsKey(gameAction)
                        ? InputManager.Instance.KeybindManager.Keybindings[gameAction].ToString()
                        : "Not Bound";

                    canvas.DrawString(font, $"{actions[i]}: {keyText}", new Vector2(100, 75 + i * 25), color);
                }
            }

            if (_waitingForKey)
            {
                canvas.DrawString(font, $"Press a new key for {actions[_selectedIndex]}...", new Vector2(300, 75 + _selectedIndex*25), Colors.Cyan);
            }
        }
    }
}
