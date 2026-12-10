using System;
using System.Collections.Generic;
using SnakeGame.Levels;
using SnakeGame.Models;

namespace SnakeGame.Engine
{
    /// <summary>Хранит клетки поля и соответствия между порталами.</summary>
    public class GameField
    {
        private readonly CellType[,] cells;
        private readonly Dictionary<GridPoint, GridPoint> portals = new Dictionary<GridPoint, GridPoint>();
        /// <summary>Ширина поля.</summary>
        public int Width { get; private set; }
        /// <summary>Высота поля.</summary>
        public int Height { get; private set; }

        /// <summary>Строит поле по конфигурации уровня.</summary>
        public GameField(int width, int height, LevelConfig level)
        {
            if (width < 12 || width > 60) throw new ArgumentOutOfRangeException(nameof(width));
            if (height < 12 || height > 60) throw new ArgumentOutOfRangeException(nameof(height));
            if (level == null) throw new ArgumentNullException(nameof(level));
            Width = width;
            Height = height;
            cells = new CellType[width, height];
            foreach (GridPoint point in level.Walls) SetCell(point, CellType.Wall);
            foreach (GridPoint point in level.Obstacles) SetCell(point, CellType.Obstacle);
            foreach (KeyValuePair<GridPoint, GridPoint> pair in level.Portals)
            {
                GridPoint reverse;
                if (pair.Key == pair.Value || !Contains(pair.Value) ||
                    !level.Portals.TryGetValue(pair.Value, out reverse) || reverse != pair.Key)
                    throw new ArgumentException("Порталы должны образовывать пары.", nameof(level));
                SetCell(pair.Key, CellType.Portal);
                portals.Add(pair.Key, pair.Value);
            }
        }

        /// <summary>Проверяет, находится ли точка внутри поля.</summary>
        public bool Contains(GridPoint point)
        {
            return point.X >= 0 && point.X < Width && point.Y >= 0 && point.Y < Height;
        }

        /// <summary>Возвращает тип клетки.</summary>
        public CellType GetCell(GridPoint point)
        {
            if (!Contains(point)) throw new ArgumentOutOfRangeException(nameof(point));
            return cells[point.X, point.Y];
        }

        /// <summary>Проверяет столкновение со стеной или препятствием.</summary>
        public bool IsBlocked(GridPoint point)
        {
            if (!Contains(point)) return true;
            CellType type = GetCell(point);
            return type == CellType.Wall || type == CellType.Obstacle;
        }

        /// <summary>Возвращает выход портала, если точка является входом.</summary>
        public bool TryGetPortalExit(GridPoint point, out GridPoint exit)
        {
            return portals.TryGetValue(point, out exit);
        }

        /// <summary>Возвращает копию клеток для генератора еды.</summary>
        public CellType[,] GetCells()
        {
            return (CellType[,])cells.Clone();
        }

        /// <summary>Заполняет свободную клетку, проверяя пересечения объектов.</summary>
        private void SetCell(GridPoint point, CellType type)
        {
            if (!Contains(point)) throw new ArgumentOutOfRangeException(nameof(point));
            if (GetCell(point) != CellType.Empty)
                throw new ArgumentException("Объекты уровня пересекаются.", nameof(point));
            cells[point.X, point.Y] = type;
        }
    }
}
