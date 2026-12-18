using BulletHellGame.Presentation.Scenes;

namespace BulletHellGame.Logic.Managers
{
    public class InputManager
    {
        private static InputManager _instance;
        public static InputManager Instance => _instance ??= new InputManager();

        private static readonly Key[] AllKeys = Enum.GetValues<Key>();
        private static HashSet<Key> _lastKeyboard = new();
        private static HashSet<Key> _currentKeyboard = new();
        private Dictionary<GameAction, string> _soundMap = new(); // Map of GameAction to sound names

        private KeybindManager _keybindManager;

        public KeybindManager KeybindManager => _keybindManager;

        private InputManager()
        {
            _keybindManager = new KeybindManager();
            SceneManager.Instance.SceneChanged += SetSoundMapForCurrentScene;
            SetSoundMapForCurrentScene();
        }

        public bool KeyPressed(Key key)
        {
            return _currentKeyboard.Contains(key) && !_lastKeyboard.Contains(key);
        }

        public bool KeyReleased(Key key)
        {
            return _lastKeyboard.Contains(key) && !_currentKeyboard.Contains(key);
        }

        public bool ActionPressed(GameAction action)
        {
            bool pressed = KeyPressed(_keybindManager.Keybindings[action]);

            if (pressed) PlaySoundForAction(action);

            return pressed;
        }

        public bool ActionReleased(GameAction action)
        {
            return KeyReleased(_keybindManager.Keybindings[action]);
        }

        public bool ActionDown(GameAction action)
        {
            return _currentKeyboard.Contains(_keybindManager.Keybindings[action]);
        }

        public void Update()
        {
            (_lastKeyboard, _currentKeyboard) = (_currentKeyboard, _lastKeyboard);
            _currentKeyboard.Clear();
            foreach (Key key in AllKeys)
            {
                if (key != Key.None && Input.IsKeyPressed(key)) _currentKeyboard.Add(key);
            }
        }

        /// <summary>Keys held down as of the last <see cref="Update"/>.</summary>
        public Key[] GetPressedKeys()
        {
            var keys = new Key[_currentKeyboard.Count];
            _currentKeyboard.CopyTo(keys);
            return keys;
        }

        public void RebindKey(GameAction action, Key newKey)
        {
            _keybindManager.SetKeybind(action, newKey);
        }

        // Maps GameActions to sounds for each scene
        private void SetSoundMapForCurrentScene()
        {
            IScene scene = SceneManager.Instance.GetCurrentScene();
            if (scene == null) return;

            if (scene.IsMenu)
            {
                _soundMap[GameAction.MenuUp] = "menu_move";
                _soundMap[GameAction.MenuDown] = "menu_move";
                _soundMap[GameAction.Select] = "menu_select";
                _soundMap[GameAction.Pause] = "menu_back";
            }
            else
            {
                _soundMap.Clear();
            }
        }

        // Plays the sound associated with the given action
        private void PlaySoundForAction(GameAction action)
        {
            if (_soundMap.TryGetValue(action, out string soundName))
            {
                SFXManager.Instance.PlaySound(soundName, varySound: false);
            }
        }
    }
}
