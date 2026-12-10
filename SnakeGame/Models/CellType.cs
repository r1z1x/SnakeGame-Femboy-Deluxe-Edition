namespace SnakeGame.Models
{
    /// <summary>
    /// Типы клеток игрового поля.
    /// </summary>
    public enum CellType
    {
        /// <summary>Свободная клетка.</summary>
        Empty,
        /// <summary>Непроходимая стена.</summary>
        Wall,
        /// <summary>Портал (телепортация в парную точку).</summary>
        Portal,
        /// <summary>Внутреннее препятствие (камень/лабиринт).</summary>
        Obstacle
    }
}
