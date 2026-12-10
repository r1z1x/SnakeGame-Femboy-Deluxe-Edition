using System;
using System.Collections.Generic;
using SnakeGame.Models;
using SnakeGame.Levels;

namespace SnakeGame.Engine
{
    /// <summary>Управляет состоянием игры независимо от формы.</summary>
    public class GameEngine
    {
        private readonly GameSettings settings;
        private readonly FoodSpawner spawner = new FoodSpawner();
        private IReadOnlyList<LevelConfig> levels;
        private int eatenCount;
        /// <summary>Текущая змейка.</summary>
        public SnakeEntity Snake { get; private set; }
        /// <summary>Игровое поле.</summary>
        public GameField Field { get; private set; }
        /// <summary>Номер уровня, начиная с нуля.</summary>
        public int LevelIndex { get; private set; }
        /// <summary>Конфигурация текущего уровня.</summary>
        public LevelConfig Level { get { return levels[LevelIndex]; } }
        /// <summary>Общий счёт.</summary>
        public int Score { get; private set; }
        /// <summary>Очки текущего уровня.</summary>
        public int LevelScore { get; private set; }
        /// <summary>Текущая еда.</summary>
        public FoodItem Food { get { return spawner.CurrentFood; } }
        /// <summary>Признак победы.</summary>
        public bool Won { get; private set; }
        /// <summary>Признак завершения игры.</summary>
        public bool Finished { get; private set; }
        /// <summary>Сообщение о завершении.</summary>
        public string Message { get; private set; }
        /// <summary>Интервал движения.</summary>
        public int Interval { get; private set; }

        /// <summary>Создаёт игровой движок.</summary>
        public GameEngine(GameSettings settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            this.settings = settings;
            Reset();
        }

        /// <summary>Начинает игру с первого уровня.</summary>
        public void Reset()
        {
            levels = LevelFactory.CreateLevels(settings.GridWidth, settings.GridHeight);
            LevelIndex = 0;
            Score = 0;
            eatenCount = 0;
            Won = Finished = false;
            Message = "";
            LoadLevel();
        }

        /// <summary>Создаёт поле и змейку текущего уровня.</summary>
        private void LoadLevel()
        {
            Field = new GameField(settings.GridWidth, settings.GridHeight, Level);
            Snake = new SnakeEntity(new GridPoint(Field.Width / 2, Field.Height / 2), Direction.Right, 4);
            LevelScore = 0;
            UpdateInterval();
            SpawnFood();
        }

        /// <summary>Пересчитывает скорость без накопления ошибок округления.</summary>
        private void UpdateInterval()
        {
            Interval = Math.Max(40, (int)Math.Round(settings.BaseTickIntervalMs * Level.SpeedFactor *
                Math.Pow(settings.AccelerationFactor, eatenCount)));
        }

        /// <summary>Создаёт еду только на пустой клетке.</summary>
        private void SpawnFood()
        {
            if (!spawner.Spawn(Field.Width, Field.Height, Snake.Body, Field.GetCells()))
                CompleteLevel();
        }

        /// <summary>Завершает текущий уровень.</summary>
        private void CompleteLevel()
        {
            if (LevelIndex + 1 < levels.Count)
            {
                LevelIndex++;
                LoadLevel();
                return;
            }
            Won = Finished = true;
            Message = "Все уровни пройдены!";
        }

        /// <summary>Выполняет один ход и проверяет результат.</summary>
        public void Tick(int elapsedMs)
        {
            if (elapsedMs < 0) throw new ArgumentOutOfRangeException(nameof(elapsedMs));
            if (Finished) return;
            spawner.Tick(elapsedMs);
            if (Food == null) SpawnFood();
            if (Finished) return;
            FoodItem food = Food;
            if (!Snake.Move(Field.Width, Field.Height, Level.WrapAroundWalls, food.Position, Field))
            {
                Finished = true;
                Message = Snake.LastCollision == CollisionType.Wall ? "Столкновение со стеной или камнем" : "Столкновение с телом";
                return;
            }
            if (Snake.Head == food.Position)
            {
                eatenCount++;
                UpdateInterval();
                Score += 10;
                LevelScore += 10;
                spawner.Clear();
                if (LevelScore >= Level.TargetScore) CompleteLevel();
                else SpawnFood();
            }
        }
    }
}
