
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGAME1
{
    public partial class Form2 : Form
    {
        private Snake snake;
        private Food food;

        private int cellSize = 20;
        private int score = 0;
        private int startSize;
        private int speed;
        private string playerName;
        private bool wallsOn;
        private bool isGameOver = false;

        private Rectangle topWall, bottomWall, leftWall, rightWall;
        private int horizontalWall = 35;
        private int verticalWall = 70;

        private int secondsElapsed = 0;
        private Timer gameTimer = new Timer();

        public Form2(string name, int startSize, bool wallsOn, int speed)
        {
            InitializeComponent();
            KeyPreview = true;

            playerName = name;
            this.startSize = startSize;
            this.wallsOn = wallsOn;
            this.speed = speed;

            this.DoubleBuffered = true;
            panel1.DoubleBuffered(true);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            lblPlayer.Text = $"Player: {playerName}";
            lblScore.Text = "Score: 0";
            lblTimer.Text = "Time: 0s";

            CreateWalls();
            StartGame();
            panel1.Focus();
        }

        private void CreateWalls()
        {
            int w = panel1.Width;
            int h = panel1.Height;

            topWall = new Rectangle(0, 0, w, horizontalWall);
            bottomWall = new Rectangle(0, h - horizontalWall, w, horizontalWall);
            leftWall = new Rectangle(0, 0, verticalWall, h);
            rightWall = new Rectangle(w - verticalWall, 0, verticalWall, h);
        }

        private void StartGame()
        {
            score = 0;
            secondsElapsed = 0;
            lblScore.Text = "Score: 0";
            lblTimer.Text = "Time: 0s";
            isGameOver = false;

            // Snake starts with 1 segment
            snake = new Snake(1);

            // Generate food
            food = new Food();
            food.Generate(panel1.Width / cellSize, panel1.Height / cellSize);

            // Movement timer
            timer1.Interval = Math.Max(50, speed); // minimum interval 50ms
            timer1.Tick += timer1_Tick;
            timer1.Start();

            // Game elapsed timer
            gameTimer.Interval = 1000; // 1 second
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            secondsElapsed++;
            lblTimer.Text = $"Time: {secondsElapsed}s";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (isGameOver) return;

            snake.Move();

            // Check food collision
            if (snake.Body[0] == food.Position)
            {
                score++;
                lblScore.Text = "Score: " + score;

                // Grow every 2 foods eaten
                if (score % 2 == 0)
                    snake.Grow();

                food.Generate(panel1.Width / cellSize, panel1.Height / cellSize,
              leftWall.Width, topWall.Height, rightWall.Width, bottomWall.Height);

                // Speed up every 5 points
                if (score > 0 && score % 5 == 0)
                    timer1.Interval = Math.Max(50, timer1.Interval - 10);
            }

            // Check wall collision
            Point head = snake.Body[0];
            Rectangle headRect = new Rectangle(head.X * cellSize, head.Y * cellSize, cellSize, cellSize);

            if (wallsOn &&
                (headRect.IntersectsWith(topWall) ||
                 headRect.IntersectsWith(bottomWall) ||
                 headRect.IntersectsWith(leftWall) ||
                 headRect.IntersectsWith(rightWall)))
            {
                GameOver();
            }

            panel1.Invalidate();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (snake == null || food == null) return;

            Graphics g = e.Graphics;

            // Draw walls
            Brush wallBrush = new SolidBrush(Color.FromArgb(120, Color.Black));
            g.FillRectangle(wallBrush, topWall);
            g.FillRectangle(wallBrush, bottomWall);
            g.FillRectangle(wallBrush, leftWall);
            g.FillRectangle(wallBrush, rightWall);

            // Draw snake
            for (int i = 0; i < snake.Body.Count; i++)
            {
                Brush snakeBrush = i == 0 ? Brushes.DarkGreen : Brushes.LimeGreen;
                g.FillEllipse(snakeBrush, snake.Body[i].X * cellSize, snake.Body[i].Y * cellSize, cellSize, cellSize);
            }

            // Draw food
            g.FillEllipse(Brushes.Red, food.Position.X * cellSize, food.Position.Y * cellSize, cellSize, cellSize);

            g.DrawRectangle(Pens.White, 0, 0, panel1.Width - 1, panel1.Height - 1);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (snake != null)
            {
                if (keyData == Keys.Up && snake.Direction.Y != 1) snake.Direction = new Point(0, -1);
                if (keyData == Keys.Down && snake.Direction.Y != -1) snake.Direction = new Point(0, 1);
                if (keyData == Keys.Left && snake.Direction.X != 1) snake.Direction = new Point(-1, 0);
                if (keyData == Keys.Right && snake.Direction.X != -1) snake.Direction = new Point(1, 0);
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnPause_Click(object sender, EventArgs e) => timer1.Stop();
        private void btnResume_Click(object sender, EventArgs e) => timer1.Start();
        private void btnRestart_Click(object sender, EventArgs e) => StartGame();

        private void GameOver()
        {
            timer1.Stop();
            gameTimer.Stop();
            isGameOver = true;

            MessageBox.Show($"🎉 GAME OVER 🎉\nPlayer: {playerName}\nScore: {score}\nTime: {secondsElapsed}s",
                "Snake Game", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            new Form1().Show();
        }
    }

    public static class Extensions
    {
        public static void DoubleBuffered(this Control control, bool enable)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop.SetValue(control, enable, null);
        }
    }
}

