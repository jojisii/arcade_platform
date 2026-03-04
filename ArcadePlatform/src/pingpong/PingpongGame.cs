using Raylib_cs;
using System.Numerics;

namespace ArcadePlatform.PingPong {
    public class PingpongGame {
        int screen_width, screen_height;
        Ball ball;
        Paddle player;
        CpuPaddle cpu;
        public int player_score = 0;
        public int cpu_score = 0;
        Random rand = new Random();
        public PingpongGame(int w, int h) {
            screen_width = w; screen_height = h;
            ball = new Ball { radius = 20, x = w / 2, y = h / 2, speed_x = 5, speed_y = 5 };
            player = new Paddle { width = 25, height = 120, x = w - 25 - 10, y = h / 2 - 60, speed = 7 };
            cpu = new CpuPaddle { width = 25, height = 120, x = 10, y = h / 2 - 60, speed = 6.5f };
        }

        public void Update() {
            ball.Update(screen_height);
            player.Update(screen_height);
            cpu.Update(ball.y, ball.speed_x, ball.x, screen_width, screen_height);

            bool hitPlayer = Raylib.CheckCollisionCircleRec(new Vector2(ball.x, ball.y), ball.radius, new Rectangle(player.x, player.y, player.width, player.height));
            bool hitCpu = Raylib.CheckCollisionCircleRec(new Vector2(ball.x, ball.y), ball.radius, new Rectangle(cpu.x, cpu.y, cpu.width, cpu.height));

            if (hitPlayer)
            {
                ball.speed_x *= -1.1f;
                ball.speed_y *= 1.1f;
                ball.x = player.x - ball.radius - 1;
            }

            if (hitCpu)
            {
                ball.speed_x *= -1;
                ball.speed_y *= 1;
                ball.x = cpu.x + cpu.width + ball.radius + 1;
            }
            ball.speed_x = Math.Clamp(ball.speed_x, -18, 18);
            ball.speed_y = Math.Clamp(ball.speed_y, -18, 18);

            if (ball.x < 0) { player_score++; ResetBall(); }
            if (ball.x > screen_width) { cpu_score++; ResetBall(); }
        }

        private void ResetBall() {
            ball.x = screen_width / 2;
            ball.y = screen_height / 2;
            int directionY = rand.Next(0, 2) == 0 ? 1 : -1;
            int directionX = rand.Next(0, 2) == 0 ? 1 : -1;

            ball.speed_x = 5 * directionX;
            ball.speed_y = 5 * directionY;
        }

        public void Draw() {
            Raylib.ClearBackground(new Color(211,145,210,255));
            Raylib.DrawRectangle(screen_width/2, 0, screen_width/2, screen_height, new Color(211, 153, 207, 255));
            Raylib.DrawCircle(screen_width/2, screen_height/2, 150, new Color(211, 130, 210, 255));
            Raylib.DrawLine(screen_width/2, 0, screen_width/2, screen_height, new Color(43,51,1,55));
            ball.Draw();
            cpu.Draw();
            player.Draw();
            Raylib.DrawText($"{cpu_score}", screen_width / 4 - 20, 20, 80, new Color(43,51,24,255));
            Raylib.DrawText($"{player_score}", 3 * screen_width / 4 - 20, 20, 80, new Color(43,51,24,255));
        }
    }

    public class Ball {
        public float x, y;
        public float radius;
        public float speed_x, speed_y;

        public void Update(int screenHeight) {
            x += speed_x;
            y += speed_y;
            if (y - radius < 0 || y + radius > screenHeight) speed_y *= -1;
        }

        public void Draw() {
            Raylib.DrawCircle((int)x, (int)y, radius, new Color(43,51,24,255));
        }
    }

    public class Paddle {
        public float x, y;
        public int width, height;
        public float speed;
        public virtual void Update(int screenHeight) {
            if (Raylib.IsKeyDown(KeyboardKey.Up)) y -= speed;
            if (Raylib.IsKeyDown(KeyboardKey.Down)) y += speed;
            if (y < 0) y = 0;
            if (y > screenHeight - height) y = screenHeight - height;
        }
        public virtual void Draw() {
            Raylib.DrawRectangle((int)x, (int)y, width, height, new Color(43,51,24,255));
        }
    }

    public class CpuPaddle : Paddle
    {
        public void Update(float ballY, float ballSpeedX, float ballX, int screenWidth, int screenHeight)
        {

            float targetY = screenHeight / 2; 
            if (ballSpeedX < 0 && ballX < screenWidth * 0.75f)
            {
                targetY = ballY;
            }
            if (y + height / 2 < targetY - 15)
            {
                y += speed;
            }
            else if (y + height / 2 > targetY + 15)
            {
                y -= speed;
            }

            if (y < 0) y = 0;
            if (y > screenHeight - height) y = screenHeight - height;
        }
    }
}
