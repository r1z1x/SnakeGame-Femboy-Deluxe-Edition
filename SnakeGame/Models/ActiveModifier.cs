using System;

namespace SnakeGame.Models
{
    /// <summary>Временный эффект еды. Применение эффектов добавляется позже.</summary>
    public class ActiveModifier
    {
        /// <summary>Тип эффекта.</summary>
        public FoodType Type { get; private set; }
        /// <summary>Оставшееся время действия в миллисекундах.</summary>
        public int RemainingMs { get; private set; }
        /// <summary>Создаёт временный эффект.</summary>
        public ActiveModifier(FoodType type, int durationMs)
        {
            if (!Enum.IsDefined(typeof(FoodType), type) || type == FoodType.Regular || type == FoodType.Scissors)
                throw new ArgumentOutOfRangeException(nameof(type));
            if (durationMs <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationMs));
            Type = type;
            RemainingMs = durationMs;
        }
        /// <summary>Обновляет время эффекта и сообщает о его завершении.</summary>
        public bool Tick(int elapsedMs)
        {
            if (elapsedMs < 0)
                throw new ArgumentOutOfRangeException(nameof(elapsedMs));
            RemainingMs = Math.Max(0, RemainingMs - elapsedMs);
            return RemainingMs == 0;
        }
    }
}
