SnakeGame/
├── Models/
│   ├── GridPoint.cs          // struct (координаты X, Y на сетке) Y
│   ├── Direction.cs          // enum (Up, Down, Left, Right) Y
│   ├── CellType.cs           // enum (Empty, Wall, Portal, Obstacle)
│   ├── FoodType.cs           // enum (Regular, GoldenApple, Scissors, Freeze, Ghost) Y
│   ├── FoodItem.cs           // класс еды (позиция, тип, время жизни)
│   ├── ActiveModifier.cs     // класс активного эффекта (тип, оставшееся время)
│   └── GameSettings.cs       // класс параметров (размер сетки, базовая скорость, множитель, звук) Y
├── Levels/
│   ├── LevelConfig.cs        // модель уровня (стены, порталы, цель по очкам/длине)
│   └── LevelFactory.cs       // генератор 3+ уровней (открытый, арена, лабиринт с порталами)
├── Engine/
│   ├── SnakeEntity.cs        // LinkedList<GridPoint> — тело змейки, рост, обрезка хвоста
│   ├── GameField.cs          // CellType[,] + Dictionary<GridPoint, GridPoint> для порталов
│   ├── FoodSpawner.cs        // спавн еды с учётом свободных клеток и таймеров исчезновения
│   └── GameEngine.cs         // главный контроллер (игровой тик, коллизии, эффекты, очки)
├── Services/
│   ├── InputValidator.cs     // строгая валидация настроек с выбросом/обработкой исключений
│   └── SoundManager.cs       // воспроизведение фоновой музыки и эффектов (System.Media / MCI)
└── UI/
    ├── MainForm.cs           // игровое окно, таймер, отрисовка через Graphics
    └── SettingsForm.cs       // окно параметров сложности и громкости