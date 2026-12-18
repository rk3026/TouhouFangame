using System.Linq;

namespace BulletHellGame.Logic.Managers
{
    public class ShaderManager
    {
        private static ShaderManager _instance;
        public static ShaderManager Instance => _instance ??= new ShaderManager();

        public bool ShaderEnabled { get; set; }
        public ShaderMaterial ActiveShader { get; private set; }
        public Dictionary<string, ShaderMaterial> Shaders { get; private set; }

        public IReadOnlyList<string> ShaderNames => Shaders.Keys.ToList();

        private ShaderManager()
        {
            Shaders = new Dictionary<string, ShaderMaterial>();
            ShaderEnabled = false;
        }

        public void StoreShader(string shaderName, ShaderMaterial shader)
        {
            Shaders[shaderName] = shader;
        }

        public void SetActiveShader(string shaderName)
        {
            if (Shaders.TryGetValue(shaderName, out var shader))
            {
                ActiveShader = shader;
            }
        }
    }
}
