using System;
using System.Collections.Generic;
using SnakeGame.Models;

namespace SnakeGame.Levels
{
    /// <summary>Хранит параметры одного уровня.</summary>
    public class LevelConfig
    {
        /// <summary>Название уровня.</summary>
        public string Name { get; private set; }
        /// <summary>Разрешён ли переход через границы.</summary>
        public bool WrapAroundWalls { get; private set; }
        /// <summary>Количество очков для прохождения уровня.</summary>
        public int TargetScore { get; private set; }
        /// <summary>Множитель интервала игрового таймера.</summary>
        public double SpeedFactor { get; private set; }
        /// <summary>Стены уровня.</summary>
        public IReadOnlyList<GridPoint> Walls { get; private set; }
        /// <summary>Внутренние препятствия.</summary>
        public IReadOnlyList<GridPoint> Obstacles { get; private set; }
        /// <summary>Парные порталы.</summary>
        public IReadOnlyDictionary<GridPoint, GridPoint> Portals { get; private set; }

        /// <summary>Создаёт уровень и проверяет его основные параметры.</summary>
        public LevelConfig(string name, bool wrap, int targetScore, double speedFactor,
            IEnumerable<GridPoint> walls, IEnumerable<GridPoint> obstacles,
            IDictionary<GridPoint, GridPoint> portals)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Пустое название.", nameof(name));
            if (targetScore <= 0) throw new ArgumentOutOfRangeException(nameof(targetScore));
            if (double.IsNaN(speedFactor) || speedFactor <= 0 || speedFactor > 1)
                throw new ArgumentOutOfRangeException(nameof(speedFactor));
            if (walls == null) throw new ArgumentNullException(nameof(walls));
            if (obstacles == null) throw new ArgumentNullException(nameof(obstacles));
            if (portals == null) throw new ArgumentNullException(nameof(portals));
            Name = name;
            WrapAroundWalls = wrap;
            TargetScore = targetScore;
            SpeedFactor = speedFactor;
            Walls = new List<GridPoint>(walls).AsReadOnly();
            Obstacles = new List<GridPoint>(obstacles).AsReadOnly();
            Portals = new System.Collections.ObjectModel.ReadOnlyDictionary<GridPoint, GridPoint>(
                new Dictionary<GridPoint, GridPoint>(portals));
        }
    }
}
