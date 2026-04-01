using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace BreakoutGame
{
    public partial class Form1 : Form
    {
        private Timer gameTimer;
        private Stopwatch stopwatch = new Stopwatch();

        private Rectangle paddle;
        private Rectangle ball;
        private int ballX = 5;
        private int ballY = -5;

        private List<Rectangle> bricks = new List<Rectangle>();
        private int brickRows = 3;
        private int brickCols = 7;
        private int brickWidth = 100;
        private int brickHeight = 30;

        private int level = 1;
        private int score = 0;
        private int lives = 3;

        private bool moveLeft = false;
        private bool moveRight = false;


        private Image backgroundImage = Image.FromFile("background.png");
        private Image paddleImage = Image.FromFile("player1_block.png");
        private Image brickImage = Image.FromFile("bricks.png");




        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ClientSize = new Size(800, 600);
            this.Text = "Breakout Game - Level 1";

            paddle = new Rectangle(350, 550, 100, 20);
            ball = new Rectangle(390, 530, 20, 20);

            InitializeBricks();

            gameTimer = new Timer();
            gameTimer.Interval = 20;
            gameTimer.Tick += GameTick;
            gameTimer.Start();

            stopwatch.Start();

            this.Paint += DrawGame;
            this.KeyDown += HandleKeyDown;
            this.KeyUp += HandleKeyUp;
        }

        private void InitializeBricks()
        {
            bricks.Clear();
            int spacingX = 10;
            int spacingY = 10;

            int totalWidth = (brickWidth + spacingX) * brickCols - spacingX;
            int startX = (this.ClientSize.Width - totalWidth) / 2; // ✅ Center horizontally
            int startY = 50;

            for (int row = 0; row < brickRows; row++)
            {
                for (int col = 0; col < brickCols; col++)
                {
                    int x = startX + col * (brickWidth + spacingX);
                    int y = startY + row * (brickHeight + spacingY);
                    bricks.Add(new Rectangle(x, y, brickWidth, brickHeight));
                }
            }
        }


        private void HandleKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                moveLeft = true;
            if (e.KeyCode == Keys.Right)
                moveRight = true;
        }

        private void HandleKeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                moveLeft = false;
            if (e.KeyCode == Keys.Right)
                moveRight = false;
        }

        private void GameTick(object sender, EventArgs e)
        {
            // Paddle movement
            if (moveLeft && paddle.Left > 0)
                paddle.X -= 8;
            if (moveRight && paddle.Right < this.ClientSize.Width)
                paddle.X += 8;

            // Ball movement
            ball.X += ballX;
            ball.Y += ballY;

            if (ball.Left <= 0 || ball.Right >= this.ClientSize.Width)
                ballX = -ballX;

            if (ball.Top <= 0)
                ballY = -ballY;

            if (ball.IntersectsWith(paddle))
                ballY = -Math.Abs(ballY);

            // Brick collision
            for (int i = 0; i < bricks.Count; i++)
            {
                if (ball.IntersectsWith(bricks[i]))
                {
                    bricks.RemoveAt(i);
                    ballY = -ballY;
                    score++;
                    break;
                }
            }

            if (ball.Bottom >= this.ClientSize.Height)
            {
                lives--;
                if (lives <= 0)
                {
                    gameTimer.Stop();
                    stopwatch.Stop();

                    var result = MessageBox.Show(
                        $"Game Over!\nScore: {score}\nTime: {GetFormattedTime()}\n\nPlay again?",
                        "Game Over",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        RestartGame();
                    }
                    else
                    {
                        this.Close();
                    }
                }

                else
                {
                    ResetBall();
                }
            }

            // Level complete
            if (bricks.Count == 0)
            {
                level++;

                if (level > 3)
                {
                    gameTimer.Stop();
                    stopwatch.Stop();

                    var result = MessageBox.Show(
                        $"🎉 You won all 3 levels!\nFinal Score: {score}\nTime: {GetFormattedTime()}\n\nPlay again?",
                        "Victory!",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        RestartGame();
                    }
                    else
                    {
                        this.Close();
                    }
                }

                else
                {
                    this.Text = $"Breakout Game - Level {level}";

                    brickRows += 1;

                    // ✅ Double the ball speed each level
                    int speedMultiplier = (int)Math.Pow(2, level - 1); // 1, 2, 4
                    ballX = 4 * speedMultiplier * Math.Sign(ballX);
                    ballY = -4 * speedMultiplier;

                    // Optional: shrink paddle a bit each level
                    int newWidth = Math.Max(80, paddle.Width - 20);
                    paddle = new Rectangle(paddle.X, paddle.Y, newWidth, paddle.Height);

                   // MessageBox.Show($"Level {level} starting!\nSpeed increased x{speedMultiplier}!", "⚡ Get Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ResetBall();
                    InitializeBricks();
                }
            }



            this.Invalidate();
        }

        private void ResetBall()
        {
            ball = new Rectangle(390, 530, 20, 20);
            paddle = new Rectangle(325, 550, 150, 50);

        }

        private string GetFormattedTime()
        {
            TimeSpan ts = stopwatch.Elapsed;
            return $"{ts.Minutes:D2}:{ts.Seconds:D2}";
        }

        private void DrawGame(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Draw background
            g.DrawImage(backgroundImage, 0, 0, this.ClientSize.Width, this.ClientSize.Height);

            // Draw image centered inside paddle hitbox and scale up
            int targetHeight = 60; // scale height
            int targetWidth = 170; // scale width
            int imageX = paddle.X;
            int imageY = paddle.Y + (paddle.Height - targetHeight) / 2;

            g.DrawImage(paddleImage, imageX, imageY, targetWidth, targetHeight);

            g.FillEllipse(Brushes.Red, ball);

            // Draw bricks
            foreach (var brick in bricks)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(brick, Color.LimeGreen, Color.DarkGreen, LinearGradientMode.Vertical))
                {
                    g.FillRectangle(brush, brick);
                }

                using (Pen borderPen = new Pen(Color.Black, 2))
                {
                    g.DrawRectangle(borderPen, brick);
                }

                // Optional: Inner shading for style
                Rectangle inner = new Rectangle(brick.X + 4, brick.Y + 4, brick.Width - 8, brick.Height - 8);
                using (SolidBrush innerBrush = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                {
                    g.FillRectangle(innerBrush, inner);
                }
            }

            // Centered HUD
            string hud = $"Level: {level}   Score: {score}   Lives: {lives}   Time: {GetFormattedTime()}";
            var hudFont = new Font("Segoe UI", 14, FontStyle.Bold);
            var hudSize = g.MeasureString(hud, hudFont);
            var hudX = (this.ClientSize.Width - hudSize.Width) / 2;

            g.DrawString(hud, hudFont, Brushes.White, hudX, 10);
        }
        private void RestartGame()
        {
            level = 1;
            score = 0;
            lives = 3;
            brickRows = 3;

            ballX = 5;
            ballY = -5;

            paddle = new Rectangle(325, 550, 150, 50);
            ResetBall();
            InitializeBricks();
            stopwatch.Restart();
            gameTimer.Start();
            this.Text = "Breakout Game - Level 1";
        }

    }
}
