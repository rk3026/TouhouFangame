using System.IO;
using BulletHellGame.Logic.Managers;
using BulletHellGame.DataAccess.DataTransferObjects;

namespace BulletHellGame.Presentation.Scenes
{
    public class GameplayScene : IScene
    {
        private LevelData _levelData;
        private EntityManager _entityManager;
        private SystemManager _systemManager;

        public bool IsOverlay => false;
        public bool IsMenu => false;

        public GameplayScene(LevelData levelData)
        {
        }

        public void Load()
        {
            // Load level data from a JSON file
            string levelFilePath = "res://Data/Levels/level1.json";
            ///_levelData = LevelManager.LoadLevel(levelFilePath);

            // Load assets like _stageBackground and music
            Texture2D background = GD.Load<Texture2D>(_levelData.Background);
            AudioStream music = GD.Load<AudioStream>(_levelData.Music);

            // Play _stageBackground music and initialize other assets
        }

        public void Update(double delta)
        {
            /*
            // Use level data to spawn enemies at the appropriate times
            foreach (var enemy in _levelData.Enemies)
            {
                if (delta.TotalGameTime.TotalSeconds >= enemy.SpawnTime)
                {
                    // Spawn the enemy based on the data
                    var newEnemy = EntityManager.Instance.SpawnEnemy(enemy.Type, enemy.SpawnPosition);
                    HealthComponent health = newEnemy.GetComponent<HealthComponent>();
                    health.Heal(health.MaxHealth);
                    newEnemy.AddComponent(new MovementPatternComponent(newEnemy, enemy.MovementPattern));

                    // Handle bullet patterns
                    if (enemy.BulletPattern != null)
                    {
                        newEnemy.AddComponent(new BulletPatternComponent(newEnemy, enemy.BulletPattern.Type, enemy.BulletPattern.Speed, enemy.BulletPattern.FireRate));
                    }
                }
            }

            // Handle boss spawning
            if (_levelData.Boss != null && delta.TotalGameTime.TotalSeconds >= _levelData.Boss.SpawnTime)
            {
                var boss = EntityManager.Instance.SpawnBoss(_levelData.Boss.Name, _levelData.Boss.SpawnPosition);
                boss.BuildHealth(_levelData.Boss.Health);

                foreach (var phase in _levelData.Boss.Phases)
                {
                    boss.AddPhase(phase.HealthThreshold, phase.BulletPatterns);
                }
            }
            */
        }

        public void Draw(Canvas canvas)
        {
            _systemManager.Draw(_entityManager, canvas);
        }
    }
}