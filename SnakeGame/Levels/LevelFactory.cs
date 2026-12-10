using System;
using System.Collections.Generic;
using SnakeGame.Models;

namespace SnakeGame.Levels
{
    /// <summary>Создаёт три стандартных уровня игры.</summary>
    public static class LevelFactory
    {
        /// <summary>Возвращает уровни для поля заданного размера.</summary>
        public static IReadOnlyList<LevelConfig> CreateLevels(int width, int height)
        {
            if (width < 12 || width > 60) throw new ArgumentOutOfRangeException(nameof(width));
            if (height < 12 || height > 60) throw new ArgumentOutOfRangeException(nameof(height));
            List<LevelConfig> levels = new List<LevelConfig>();
            List<GridPoint> walls = new List<GridPoint>();
            List<GridPoint> obstacles = new List<GridPoint>();
            Dictionary<GridPoint, GridPoint> portals = new Dictionary<GridPoint, GridPoint>();
            levels.Add(new LevelConfig("Открытое поле", true, 50, 1.0, walls, obstacles, portals));

            // Граница арены. Углы добавляются только один раз.
            for (int x = 0; x < width; x++)
            {
                walls.Add(new GridPoint(x, 0));
                walls.Add(new GridPoint(x, height - 1));
            }
            for (int y = 1; y < height - 1; y++)
            {
                walls.Add(new GridPoint(0, y));
                walls.Add(new GridPoint(width - 1, y));
            }
            levels.Add(new LevelConfig("Арена", false, 80, 0.85, walls, obstacles, portals));

            // Две полосы препятствий с проходами. Центральная строка свободна.
            for (int x = 3; x < width - 3; x++)
            {
                if (x != width / 2) obstacles.Add(new GridPoint(x, height / 4));
                if (x != width / 2 - 1) obstacles.Add(new GridPoint(x, height - 1 - height / 4));
            }
            GridPoint first = new GridPoint(1, 1);
            GridPoint second = new GridPoint(width - 2, height - 2);
            portals.Add(first, second);
            portals.Add(second, first);
            levels.Add(new LevelConfig("Лабиринт", false, 120, 0.7, walls, obstacles, portals));
            return levels.AsReadOnly();
        }
    }
}
