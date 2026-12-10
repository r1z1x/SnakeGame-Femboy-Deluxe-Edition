using System;

namespace SnakeGame.Models
{
    /// <summary>Еда на игровом поле с ограниченным временем жизни.</summary>
    public class FoodItem
    {
        /// <summary>Положение еды.</summary>
        public GridPoint Position { get; private set; }
        /// <summary>Тип еды.</summary>
        public FoodType Type { get; private set; }
        /// <summary>Оставшееся время жизни в миллисекундах.</summary>
        public int LifetimeMs { get; private set; }
        /// <summary>Создаёт объект еды.</summary>
        public FoodItem(GridPoint position, FoodType type, int lifetimeMs)
        {
            if (position.X < 0 || position.Y < 0)
                throw new ArgumentOutOfRangeException(nameof(position));
            if (!Enum.IsDefined(typeof(FoodType), type))
                throw new ArgumentOutOfRangeException(nameof(type));
            if (lifetimeMs <= 0)
                throw new ArgumentOutOfRangeException(nameof(lifetimeMs));
            Position = position;
            Type = type;
            LifetimeMs = lifetimeMs;
        }
        /// <summary>Уменьшает время жизни и возвращает true при исчезновении.</summary>
        public bool Tick(int elapsedMs)
        {
            if (elapsedMs < 0)
                throw new ArgumentOutOfRangeException(nameof(elapsedMs));
            LifetimeMs = Math.Max(0, LifetimeMs - elapsedMs);
            return LifetimeMs == 0;
        }
    }
}
