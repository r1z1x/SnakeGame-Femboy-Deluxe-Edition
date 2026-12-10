namespace SnakeGame.Models
{
    /// <summary>Причина остановки движения змейки.</summary>
    public enum CollisionType
    {
        /// <summary>Столкновения нет.</summary>
        None,
        /// <summary>Выход за границу поля.</summary>
        Wall,
        /// <summary>Столкновение с телом.</summary>
        Body
    }
}
