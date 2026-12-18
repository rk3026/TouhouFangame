namespace BulletHellGame.Logic.Managers
{
    public class FontManager
    {
        // The original sprite fonts were 14pt, rasterized at 96 DPI.
        private const int FontPixelSize = 19;

        private static FontManager _instance;
        public static FontManager Instance => _instance ??= new FontManager();

        private Dictionary<string, GameFont> _fonts;

        private FontManager()
        {
            _fonts = new Dictionary<string, GameFont>();
        }

        // Stores a font under a name
        public void LoadFont(string fontName, Font font)
        {
            if (!_fonts.ContainsKey(fontName)) // Avoid reloading the same font
            {
                _fonts[fontName] = new GameFont(font, FontPixelSize);
            }
        }

        // Retrieves a loaded font by name
        public GameFont GetFont(string fontName)
        {
            if (_fonts.ContainsKey(fontName))
            {
                return _fonts[fontName];
            }
            else
            {
                throw new KeyNotFoundException($"Font '{fontName}' not loaded.");
            }
        }
    }
}
