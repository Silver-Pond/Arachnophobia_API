using GalagaAPI.Models;

namespace GalagaAPI.Services
{
    public class LevelGenerator
    {
        private readonly Random _random = new();

        public Level GenerateLevel(int levelNumber)
        {
            var level = new Level { LevelNumber = levelNumber };

            int enemyCount = 10 + levelNumber * 2; // scaling difficulty
            for (int i = 0; i < enemyCount; i++)
            {
                var pattern = GetRandomPattern();
                var enemy = new Enemy
                {
                    SpawnX = _random.Next(50, 900),   // screen width positions
                    SpawnY = _random.Next(50, 300),   // top area
                    Speed = (float)(_random.NextDouble() * 3 + 1),
                    Pattern = pattern,
                    Type = GetRandomEnemyType()
                };
                level.Enemies.Add(enemy);
            }

            return level;
        }

        private string GetRandomPattern()
        {
            var patterns = new[] { "straight", "zigzag", "swoop", "cluster" };
            return patterns[_random.Next(patterns.Length)];
        }

        private string GetRandomEnemyType()
        {
            var types = new[] { "spider_blue", "spider_red", "spider_maroon" };
            return types[_random.Next(types.Length)];
        }
    }
}