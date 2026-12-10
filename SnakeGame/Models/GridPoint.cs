using System;

namespace SnakeGame.Models
{
    /// <summary>
    /// Представляет целочисленные координаты ячейки на игровом поле.
    /// </summary>
    public readonly struct GridPoint : IEquatable<GridPoint>
    {
        /// <summary>Координата по горизонтали (столбец).</summary>
        public int X { get; }

        /// <summary>Координата по вертикали (строка).</summary>
        public int Y { get; }

        /// <summary>
        /// Инициализирует новую точку на сетке.
        /// </summary>
        public GridPoint(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Смещает точку на заданное количество шагов.</summary>
        public GridPoint Offset(int dx, int dy) => new GridPoint(X + dx, Y + dy);

        /// <summary>Проверяет равенство двух точек.</summary>
        public bool Equals(GridPoint other) => X == other.X && Y == other.Y;

        public override bool Equals(object obj) => obj is GridPoint other && Equals(other);

        public override int GetHashCode() => unchecked((X * 397) ^ Y);

        public static bool operator ==(GridPoint left, GridPoint right) => left.Equals(right);

        public static bool operator !=(GridPoint left, GridPoint right) => !left.Equals(right);
    }
}
