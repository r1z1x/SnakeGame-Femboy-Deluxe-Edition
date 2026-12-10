using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeGame.Models
{
    /// <summary>
    /// Типы еды и временных модификаторов на поле.
    /// </summary>
    public enum FoodType
    {
        /// <summary>Обычная еда (+1 сегмент).</summary>
        Regular,
        /// <summary>Золотое яблоко (повышенные очки и временное ускорение).</summary>
        GoldenApple,
        /// <summary>Ножницы (укорачивают хвост на 2–3 сегмента).</summary>
        Scissors,
        /// <summary>Заморозка (временное замедление скорости).</summary>
        Freeze,
        /// <summary>Призрак (прохождение сквозь собственный хвост).</summary>
        Ghost
    }
}
