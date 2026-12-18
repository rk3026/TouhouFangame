using System.IO;
using System.Linq;
using System.Text.Json;

namespace BulletHellGame.Logic.Managers
{
    public enum GameAction
    {
        Shoot,
        Bomb,
        Slow,
        SkipText,
        Pause,
        MoveUp,
        MoveDown,
        MoveLeft,
        MoveRight,
        Select,
        MenuUp,
        MenuDown,
        MenuLeft,
        MenuRight,
    }

    public class KeybindManager
    {
        private Dictionary<GameAction, Key> _keybindings;
        private readonly string _configFilePath = ProjectSettings.GlobalizePath("user://keybindings.json");

        public Dictionary<GameAction, Key> Keybindings => _keybindings;

        public KeybindManager()
        {
            _keybindings = new Dictionary<GameAction, Key>();
            LoadDefaults();
            LoadKeybindings();
        }

        private void LoadDefaults()
        {
            _keybindings[GameAction.Shoot] = Key.Space;
            _keybindings[GameAction.Bomb] = Key.K;
            _keybindings[GameAction.Slow] = Key.Shift;
            _keybindings[GameAction.SkipText] = Key.Tab;
            _keybindings[GameAction.Pause] = Key.Escape;
            _keybindings[GameAction.MoveUp] = Key.W;
            _keybindings[GameAction.MoveDown] = Key.S;
            _keybindings[GameAction.MoveLeft] = Key.A;
            _keybindings[GameAction.MoveRight] = Key.D;
            _keybindings[GameAction.Select] = Key.Enter;

            _keybindings[GameAction.MenuUp] = Key.Up;
            _keybindings[GameAction.MenuDown] = Key.Down;
            _keybindings[GameAction.MenuLeft] = Key.Left;
            _keybindings[GameAction.MenuRight] = Key.Right;
        }

        public void ResetToDefaults()
        {
            LoadDefaults();
            SaveKeybindings();
        }

        public void SetKeybind(GameAction action, Key newKey)
        {
            if (!_keybindings.ContainsValue(newKey)) // Prevent duplicate bindings
            {
                _keybindings[action] = newKey;
                SaveKeybindings();
            }
        }

        private void SaveKeybindings()
        {
            var serializedData = _keybindings.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value.ToString());
            File.WriteAllText(_configFilePath, JsonSerializer.Serialize(serializedData, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void LoadKeybindings()
        {
            if (File.Exists(_configFilePath))
            {
                string json = File.ReadAllText(_configFilePath);
                var deserializedData = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

                if (deserializedData != null)
                {
                    foreach (var kv in deserializedData)
                    {
                        if (Enum.TryParse(kv.Key, out GameAction action) && Enum.TryParse(kv.Value, out Key key))
                        {
                            if (_keybindings.ContainsKey(action)) // Only update existing GameActions
                            {
                                _keybindings[action] = key;
                            }
                        }
                    }
                }
            }
        }

    }
}
