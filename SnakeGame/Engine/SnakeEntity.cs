using System;
using System.Collections.Generic;
using SnakeGame.Models;

namespace SnakeGame.Engine
{
    /// <summary>
    /// Класс змейки.
    /// Тело хранится в LinkedList: первый элемент списка — голова,
    /// последний — хвост. При каждом ходе голова добавляется в начало,
    /// а хвост удаляется, если змейка не ела.
    /// </summary>
    public class SnakeEntity
    {
        /// <summary>Список сегментов тела змейки.</summary>
        private LinkedList<GridPoint> body = new LinkedList<GridPoint>();

        /// <summary>Начальная длина змейки (для перезапуска).</summary>
        private int startLength;

        /// <summary>Текущее направление движения.</summary>
        private Direction direction;

        /// <summary>Направление, которое применится на следующем ходе.</summary>
        private Direction nextDirection;

        /// <summary>Сколько сегментов ещё нужно «отрастить» (хвост пока не убирать).</summary>
        private int growCounter;

        /// <summary>
        /// Создаёт змейку. Тело строится назад от головы против направления.
        /// </summary>
        public SnakeEntity(GridPoint head, Direction dir, int length)
        {
            if (length < 2)
            {
                throw new ArgumentOutOfRangeException("length", "Длина змейки должна быть не меньше 2.");
            }

            direction = dir;
            nextDirection = dir;
            startLength = length;
            Reset(head);
        }

        /// <summary>Текущая длина змейки в сегментах.</summary>
        public int Length
        {
            get { return body.Count; }
        }

        /// <summary>Причина последнего столкновения.</summary>
        public CollisionType LastCollision { get; private set; }

        /// <summary>Позиция головы змейки.</summary>
        public GridPoint Head
        {
            get { return body.First.Value; }
        }

        /// <summary>Текущее направление движения.</summary>
        public Direction Direction
        {
            get { return direction; }
        }

        /// <summary>Все сегменты тела (голова первая).</summary>
        public IEnumerable<GridPoint> Body
        {
            get { return body; }
        }

        /// <summary>
        /// Перезапускает змейку в указанной точке, сохраняя длину и направление.
        /// </summary>
        public void Reset(GridPoint head)
        {
            body.Clear();
            growCounter = 0;
            nextDirection = direction;
            LastCollision = CollisionType.None;

            GridPoint point = head;
            body.AddLast(point);

            // Достраиваем тело назад от головы
            Direction back = Opposite(direction);
            GridPoint step = DeltaFor(back);
            for (int i = 1; i < startLength; i++)
            {
                point = point.Offset(step.X, step.Y);
                body.AddLast(point);
            }
        }

        /// <summary>
        /// Запоминает новое направление. Разворот на 180 градусов запрещён.
        /// За один ход принимается только один поворот.
        /// </summary>
        public void QueueDirection(Direction dir)
        {
            // Проверяем, не пытается ли игрок развернуться
            if (!Enum.IsDefined(typeof(Direction), dir))
                throw new ArgumentOutOfRangeException(nameof(dir));

            if (nextDirection != direction || dir == Opposite(direction))
            {
                return;
            }

            nextDirection = dir;
        }

        /// <summary>
        /// Двигает змейку на одну клетку.
        /// </summary>
        /// <returns>false, если змейка врезалась в стену или в собственное тело.</returns>
        public bool Move(int gridWidth, int gridHeight, bool wrapAround, GridPoint? foodPosition = null, GameField field = null)
        {
            if (gridWidth <= 0 || gridHeight <= 0)
                throw new ArgumentOutOfRangeException("Размер поля должен быть положительным.");

            LastCollision = CollisionType.None;
            direction = nextDirection;

            GridPoint step = DeltaFor(direction);
            GridPoint next = Head.Offset(step.X, step.Y);

            // Проверка границ поля
            if (wrapAround)
            {
                // Проходим сквозь стены — переносим координату на другую сторону
                next = Wrap(next, gridWidth, gridHeight);
            }
            else if (next.X < 0 || next.X >= gridWidth || next.Y < 0 || next.Y >= gridHeight)
            {
                LastCollision = CollisionType.Wall;
                return false;
            }

            GridPoint entrance = next;
            if (field != null)
            {
                if (field.IsBlocked(next))
                {
                    LastCollision = CollisionType.Wall;
                    return false;
                }
                GridPoint exit;
                if (field.TryGetPortalExit(next, out exit)) next = exit;
            }

            // Если не растём, хвост сейчас уйдёт — его клетку можно не проверять
            bool eats = foodPosition.HasValue && next == foodPosition.Value;
            int checkCount = body.Count;
            if (growCounter == 0 && !eats)
            {
                checkCount = body.Count - 1;
            }

            // Проверка столкновения с собственным телом
            int i = 0;
            foreach (GridPoint segment in body)
            {
                if (i >= checkCount)
                {
                    break;
                }
                if (segment == next || segment == entrance)
                {
                    LastCollision = CollisionType.Body;
                    return false;
                }
                i++;
            }

            // Добавляем новую голову
            body.AddFirst(next);

            // Хвост убираем только если змейка не растёт
            if (eats)
            {
                // При поедании хвост остаётся на месте: рост сразу на этом ходе.
            }
            else if (growCounter > 0)
            {
                growCounter--;
            }
            else
            {
                body.RemoveLast();
            }

            return true;
        }

        /// <summary>
        /// Заставляет змейку вырасти на указанное число сегментов.
        /// </summary>
        public void Grow(int segments)
        {
            if (segments <= 0)
            {
                throw new ArgumentOutOfRangeException("segments", "Рост должен быть больше нуля.");
            }

            growCounter += segments;
        }

        /// <summary>Проверяет, занята ли клетка телом змейки.</summary>
        public bool Contains(GridPoint point)
        {
            foreach (GridPoint segment in body)
            {
                if (segment == point)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Возвращает направление, противоположное данному.</summary>
        public static Direction Opposite(Direction dir)
        {
            switch (dir)
            {
                case Direction.Up: return Direction.Down;
                case Direction.Down: return Direction.Up;
                case Direction.Left: return Direction.Right;
                case Direction.Right: return Direction.Left;
                default: return Direction.Right;
            }
        }

        /// <summary>Возвращает смещение на одну клетку для направления.</summary>
        public static GridPoint DeltaFor(Direction dir)
        {
            switch (dir)
            {
                case Direction.Up: return new GridPoint(0, -1);
                case Direction.Down: return new GridPoint(0, 1);
                case Direction.Left: return new GridPoint(-1, 0);
                case Direction.Right: return new GridPoint(1, 0);
                default: return new GridPoint(1, 0);
            }
        }

        /// <summary>Переносит точку через границу поля (для прохода сквозь стены).</summary>
        private static GridPoint Wrap(GridPoint point, int width, int height)
        {
            int x = point.X % width;
            int y = point.Y % height;

            if (x < 0) x = x + width;
            if (y < 0) y = y + height;

            return new GridPoint(x, y);
        }
    }
}
