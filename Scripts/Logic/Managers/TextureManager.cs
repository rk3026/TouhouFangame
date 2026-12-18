using Newtonsoft.Json.Linq;
using BulletHellGame.DataAccess.DataTransferObjects;

namespace BulletHellGame.Logic.Managers
{
    public class TextureManager
    {

        private static TextureManager _instance;
        public static TextureManager Instance => _instance ??= new TextureManager();

        // Dictionary to store sprite information by name
        private readonly Dictionary<string, SpriteData> _sprites = new();

        private readonly Dictionary<(Color, int, int), Texture2D> _pixelTextures = new();

        private TextureManager()
        {
            // Set up a default sprite:
            Texture2D texture = GetPixelTexture(Colors.Blue, 10, 10);
            SpriteData sd = new SpriteData(texture, new Dictionary<string, List<Rect2I>>(), "Default");
            _sprites.Add("Default", sd);
        }

        /// <summary>
        /// Loads all the textures on a sprite sheet given the data json file for that sheet.
        /// </summary>
        public void LoadSpriteSheetData(string jsonFilePath)
        {
            // Read and parse the JSON file
            string jsonString = Godot.FileAccess.GetFileAsString(jsonFilePath);
            JObject json = JObject.Parse(jsonString);

            // Use the file name (without extension) as the sprite sheet name
            string spriteSheetName = jsonFilePath.GetFile().GetBaseName();
            string spriteSheetTexturePath = $"res://Content/SpriteSheets/{spriteSheetName}.png";

            // Load the SpriteSheet texture
            Texture2D texture = GD.Load<Texture2D>(spriteSheetTexturePath);

            // Iterate over each sprite in the JSON
            foreach (var sprite in json.Properties())
            {
                string spriteName = sprite.Name; // Entity name (e.g., "MainMenu", "Reimu")
                JObject animationsData = (JObject)sprite.Value;

                // Skip if no animations data is present
                if (animationsData == null) continue;

                // Create a dictionary to store the animations for the sprite
                Dictionary<string, List<Rect2I>> animations = new();

                // Check for multiple animations, or just use the "Default" animation if present
                foreach (var animation in animationsData)
                {
                    string animationName = animation.Key; // Animation name like "Idle", "MoveLeft", "Default", etc.
                    var framesData = animation.Value;

                    if (framesData != null)
                    {
                        // Create a list to store the frames (rectangles) for this animation
                        List<Rect2I> frames = new();

                        // Parse each frame
                        foreach (var frame in framesData)
                        {
                            // Directly access the frame data
                            int x = (int)frame["X"];
                            int y = (int)frame["Y"];
                            int width = (int)frame["Width"];
                            int height = (int)frame["Height"];

                            // Create a Rect2I from the frame data
                            Rect2I rect = new Rect2I(x, y, width, height);
                            frames.Add(rect);
                        }

                        // Store the animation frames under its name
                        animations[animationName] = frames;
                    }
                }

                // Store the sprite information (including animations) in the _sprites dictionary
                _sprites[spriteName] = new SpriteData(texture, animations, spriteName);
            }
        }

        /// <summary>
        /// Gets a SpriteName by name.
        /// </summary>
        public SpriteData GetSpriteData(string spriteName)
        {
            if (String.IsNullOrEmpty(spriteName)) return new SpriteData(CreateTexture(1, 1, new[] { Colors.Transparent }), new Dictionary<string, List<Rect2I>>(), string.Empty);
            return _sprites.TryGetValue(spriteName, out var spriteInfo) ? spriteInfo : GetDefaultSpriteData();
        }

        public SpriteData GetDefaultSpriteData()
        {
            return _sprites["Default"];
        }

        /// <summary>A solid-color texture, cached because callers ask for it every frame.</summary>
        public Texture2D GetPixelTexture(Color color, int width, int height)
        {
            if (!_pixelTextures.TryGetValue((color, width, height), out var pixel))
            {
                Image image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
                image.Fill(Canvas.Straight(color));
                pixel = _pixelTextures[(color, width, height)] = ImageTexture.CreateFromImage(image);
            }
            return pixel;
        }

        /// <summary>Builds a texture from premultiplied pixel colors (row-major, width * height).</summary>
        public Texture2D CreateTexture(int width, int height, Color[] data)
        {
            Image image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
            for (int i = 0; i < data.Length; i++)
            {
                image.SetPixel(i % width, i / width, Canvas.Straight(data[i]));
            }
            return ImageTexture.CreateFromImage(image);
        }

    }
}
