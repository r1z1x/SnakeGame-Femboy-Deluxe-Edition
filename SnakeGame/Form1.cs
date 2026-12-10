using System;
using System.Drawing;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using SnakeGame.Engine;
using SnakeGame.Models;

namespace SnakeGame
{
    /// <summary>
    /// Главное окно игры «Змейка».
    /// Здесь находится игровой цикл (таймер), отрисовка поля
    /// и обработка клавиш управления.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>Размер одной клетки поля в пикселях.</summary>
        private const int CellSize = 20;

        /// <summary>Настройки игры.</summary>
        private readonly GameSettings settings = new GameSettings();
        /// <summary>Игровая логика.</summary>
        private GameEngine engine;
        private readonly Stopwatch foodClock = new Stopwatch();

        /// <summary>Таймер, который двигает змейку с заданным интервалом.</summary>
        private System.Windows.Forms.Timer moveTimer;

        /// <summary>Флаг: true, если игра уже проиграна.</summary>
        private bool gameOver = false;
        /// <summary>Идёт ли игра в данный момент.</summary>
        private bool running;
        /// <summary>Сообщение о завершении игры.</summary>
        private string endMessage = "";

        public Form1()
        {
            InitializeComponent();

            // Включаем двойную буферизацию у панели, чтобы не мерцало
            typeof(Panel)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(fieldPanel, true);

            fieldPanel.Paint += fieldPanel_Paint;


            // До нажатия кнопки поле неподвижно.
            ResetGame();
        }

        /// <summary>
        /// Сбрасывает состояние игры, не запуская движение.
        /// </summary>
        private void ResetGame()
        {
            if (moveTimer != null) moveTimer.Stop();
            foodClock.Reset();
            running = false;
            endMessage = "";
            engine = new GameEngine(settings);
            gameOver = false;

            // Таймер создаём один раз, потом только меняем интервал
            if (moveTimer == null)
            {
                moveTimer = new System.Windows.Forms.Timer(components);
                moveTimer.Interval = engine.Interval;
                moveTimer.Tick += moveTimer_Tick;
            }
            else
            {
                moveTimer.Interval = engine.Interval;
            }

            UpdateInfoLabel();
            fieldPanel.Invalidate();
        }

        /// <summary>Запускает новую игру с полным сбросом состояния.</summary>
        private void StartGame()
        {
            try
            {
                ResetGame();
                running = true;
                foodClock.Restart();
                moveTimer.Start();
                UpdateInfoLabel();
                fieldPanel.Invalidate();
            }
            catch (Exception ex)
            {
                FinishGame("Ошибка игры");
                MessageBox.Show(this, ex.Message, "Ошибка игры", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Останавливает оба таймера и сохраняет итоговый счёт.</summary>
        private void FinishGame(string message)
        {
            running = false;
            gameOver = true;
            endMessage = message;
            if (moveTimer != null) moveTimer.Stop();
            foodClock.Stop();
            UpdateInfoLabel();
            fieldPanel.Invalidate();
        }

        /// <summary>Обрабатывает кнопку запуска.</summary>
        private void startButton_Click(object sender, EventArgs e)
        {
            if (!running) StartGame();
        }

        /// <summary>Обрабатывает кнопку перезапуска.</summary>
        private void restartButton_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        /// <summary>Перехватывает стрелки, даже когда фокус находится на кнопке.</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                if (!running) StartGame();
                return true;
            }
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right ||
                keyData == Keys.W || keyData == Keys.A || keyData == Keys.S || keyData == Keys.D)
            {
                form1_KeyDown(this, new KeyEventArgs(keyData));
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>
        /// Вызывается каждый тик таймера: двигаем змейку и проверяем проигрыш.
        /// </summary>
        private void moveTimer_Tick(object sender, EventArgs e)
        {
            if (!running)
            {
                return;
            }

            try
            {
                // Считаем реальное прошедшее время, а не число тиков таймера.
                int elapsed = (int)Math.Min(int.MaxValue, foodClock.ElapsedMilliseconds);
                foodClock.Restart();
                engine.Tick(elapsed);
                moveTimer.Interval = engine.Interval;
                if (engine.Finished) FinishGame(engine.Message);
            }
            catch (Exception ex)
            {
                FinishGame("Ошибка игры");
                MessageBox.Show(this, ex.Message, "Ошибка игры", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateInfoLabel();
            fieldPanel.Invalidate();
        }

        /// <summary>Обновляет текст в строке состояния сверху.</summary>
        private void UpdateInfoLabel()
        {
            startButton.Enabled = !running;
            restartButton.Enabled = running || gameOver;
            if (gameOver)
                infoLabel.Text = endMessage + " | Очки: " + engine.Score;
            else if (!running)
                infoLabel.Text = "Нажмите «Играть» или Enter ♡";
            else
                infoLabel.Text = "Ур. " + (engine.LevelIndex + 1) + " " + engine.Level.Name + " | " + engine.LevelScore + "/" + engine.Level.TargetScore + " | Очки: " + engine.Score;
        }

        /// <summary>Обработка нажатий клавиш.</summary>
        private void form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!running) return;

            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.W:
                    engine.Snake.QueueDirection(Direction.Up);
                    break;

                case Keys.Down:
                case Keys.S:
                    engine.Snake.QueueDirection(Direction.Down);
                    break;

                case Keys.Left:
                case Keys.A:
                    engine.Snake.QueueDirection(Direction.Left);
                    break;

                case Keys.Right:
                case Keys.D:
                    engine.Snake.QueueDirection(Direction.Right);
                    break;

            }
        }

        /// <summary>Отрисовка игрового поля и змейки.</summary>
        private void fieldPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Рисуем сетку поля
            using (Pen gridPen = new Pen(Color.FromArgb(239, 211, 231)))
            {
                for (int x = 0; x <= settings.GridWidth; x++)
                {
                    g.DrawLine(gridPen, x * CellSize, 0, x * CellSize, settings.GridHeight * CellSize);
                }
                for (int y = 0; y <= settings.GridHeight; y++)
                {
                    g.DrawLine(gridPen, 0, y * CellSize, settings.GridWidth * CellSize, y * CellSize);
                }
            }

            if (engine == null)
            {
                return;
            }

            // Стены, камни и порталы рисуем до змейки и еды.
            for (int x = 0; x < engine.Field.Width; x++)
                for (int y = 0; y < engine.Field.Height; y++)
                {
                    CellType type = engine.Field.GetCell(new GridPoint(x, y));
                    Brush brush;
                    switch (type)
                    {
                        case CellType.Wall: brush = Brushes.Thistle; break;
                        case CellType.Obstacle: brush = Brushes.Plum; break;
                        case CellType.Portal: brush = Brushes.SkyBlue; break;
                        default: continue;
                    }
                    g.FillRectangle(brush, x * CellSize + 1, y * CellSize + 1, CellSize - 2, CellSize - 2);
                }

            // Еда рисуется отдельно от змейки, цвет зависит от её типа.
            FoodItem food = engine.Food;
            if (food != null)
            {
                using (Brush brush = new SolidBrush(GetFoodColor(food.Type)))
                    g.FillEllipse(brush, food.Position.X * CellSize + 2,
                        food.Position.Y * CellSize + 2, CellSize - 4, CellSize - 4);
            }

            // Рисуем тело змейки: голова светлее, тело темнее
            using (Brush bodyBrush = new SolidBrush(Color.FromArgb(230, 143, 191)))
            using (Brush headBrush = new SolidBrush(Color.FromArgb(180, 145, 225)))
            {
                bool isHead = true;
                foreach (GridPoint segment in engine.Snake.Body)
                {
                    Rectangle rect = new Rectangle(
                        segment.X * CellSize + 1,
                        segment.Y * CellSize + 1,
                        CellSize - 2,
                        CellSize - 2);

                    g.FillEllipse(isHead ? headBrush : bodyBrush, rect);
                    if (isHead)
                    {
                        BoyArt.DrawFace(g, rect);
                    }
                    isHead = false;
                }
            }

            // Если игра окончена — пишем это поверх поля
            if (gameOver)
            {
                using (Font font = new Font("Segoe UI", 14, FontStyle.Bold))
                g.DrawString((engine.Won ? "Победа!" : "Игра окончена!") + "\n" + endMessage + "\nОчки: " + engine.Score + " | Enter — заново",
                    font,
                    Brushes.DarkMagenta,
                    new PointF(20, 20));
            }
        }
        /// <summary>Возвращает цвет еды. Бонусы пока не создаются.</summary>
        private static Color GetFoodColor(FoodType type)
        {
            switch (type)
            {
                case FoodType.GoldenApple: return Color.Gold;
                case FoodType.Scissors: return Color.Silver;
                case FoodType.Freeze: return Color.DeepSkyBlue;
                case FoodType.Ghost: return Color.MediumPurple;
                default: return Color.DeepPink;
            }
        }
    }
}
