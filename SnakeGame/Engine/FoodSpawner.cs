using System;
using System.Collections.Generic;
using SnakeGame.Models;

namespace SnakeGame.Engine
{
    /// <summary>Создаёт еду на свободных клетках и следит за её временем жизни.</summary>
    public class FoodSpawner
    {
        /// <summary>Генератор случайных чисел для выбора клетки.</summary>
        private readonly Random random = new Random();
        /// <summary>Текущая еда или null, если её нет.</summary>
        public FoodItem CurrentFood { get; private set; }
        /// <summary>Создаёт обычную еду. Не использует занятые клетки и стены.</summary>
        public bool Spawn(int width, int height, IEnumerable<GridPoint> body,
            CellType[,] cells = null, int lifetimeMs = 15000)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (body == null)
                throw new ArgumentNullException(nameof(body));
            if (lifetimeMs <= 0)
                throw new ArgumentOutOfRangeException(nameof(lifetimeMs));
            if (cells != null && (cells.GetLength(0) != width || cells.GetLength(1) != height))
                throw new ArgumentException("Размер массива клеток не совпадает с полем.", nameof(cells));
            HashSet<GridPoint> occupied = new HashSet<GridPoint>(body);
            List<GridPoint> free = new List<GridPoint>();
            // Собираем свободные клетки: даже заполненное поле не вызовет бесконечного цикла.
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                {
                    GridPoint point = new GridPoint(x, y);
                    if (!occupied.Contains(point) && (cells == null || cells[x, y] == CellType.Empty))
                        free.Add(point);
                }
            CurrentFood = free.Count == 0 ? null : new FoodItem(free[random.Next(free.Count)], FoodType.Regular, lifetimeMs);
            return CurrentFood != null;
        }
        /// <summary>Удаляет просроченную еду.</summary>
        public void Tick(int elapsedMs)
        {
            if (elapsedMs < 0)
                throw new ArgumentOutOfRangeException(nameof(elapsedMs));
            if (CurrentFood != null && CurrentFood.Tick(elapsedMs))
                CurrentFood = null;
        }
        /// <summary>Удаляет еду, например после поедания или перезапуска.</summary>
        public void Clear()
        {
            CurrentFood = null;
        }
    }
}
