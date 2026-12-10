﻿using System;

namespace SnakeGame.Models
{
    /// <summary>
    /// Хранит изменяемые параметры сложности и звука.
    /// </summary>
    public class GameSettings
    {
        /// <summary>Ширина игрового поля в ячейках.</summary>
        public int GridWidth { get; private set; } = 25;

        /// <summary>Высота игрового поля в ячейках.</summary>
        public int GridHeight { get; private set; } = 25;

        /// <summary>Базовый интервал тика в миллисекундах (меньше = быстрее).</summary>
        public int BaseTickIntervalMs { get; private set; } = 160;

        /// <summary>Коэффициент ускорения после каждого съеденного объекта (например, 0.98).</summary>
        public double AccelerationFactor { get; private set; } = 0.98;

        /// <summary>Разрешена ли телепортация сквозь внешние границы.</summary>
        public bool WrapAroundWalls { get; private set; } = false;

        /// <summary>Громкость эффектов и музыки (0–100).</summary>
        public int Volume { get; private set; } = 70;

        /// <summary>
        /// Применяет и валидирует новые настройки игры.
        /// </summary>
        public void Update(int width, int height, int baseIntervalMs, double acceleration, bool wrapWalls, int volume)
        {
            if (width < 12 || width > 60)
                throw new ArgumentOutOfRangeException(nameof(width), "Ширина сетки должна быть от 12 до 60.");
            if (height < 12 || height > 60)
                throw new ArgumentOutOfRangeException(nameof(height), "Высота сетки должна быть от 12 до 60.");
            if (baseIntervalMs < 40 || baseIntervalMs > 500)
                throw new ArgumentOutOfRangeException(nameof(baseIntervalMs), "Интервал скорости должен быть от 40 до 500 мс.");
            if (acceleration < 0.85 || acceleration > 1.0)
                throw new ArgumentOutOfRangeException(nameof(acceleration), "Коэффициент ускорения должен быть от 0.85 до 1.0.");
            if (volume < 0 || volume > 100)
                throw new ArgumentOutOfRangeException(nameof(volume), "Громкость должна быть в диапазоне 0–100.");

            GridWidth = width;
            GridHeight = height;
            BaseTickIntervalMs = baseIntervalMs;
            AccelerationFactor = acceleration;
            WrapAroundWalls = wrapWalls;
            Volume = volume;
        }
    }
}