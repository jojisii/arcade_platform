using Raylib_cs;
using System.Numerics;
using System.Collections.Generic;

namespace ArcadePlatform.Snake {
    public class SnakeGame {
        public int Score { get; private set; } = 0;
        private Snake snake;
        private Food food;
        private bool running = false;
        private int offset, cellSize, cellCount;
        private Sound eatSound;
        private Sound hitSound;

        public SnakeGame(int offset, int cellSize, int cellCount) {
            this.offset = offset;
            this.cellSize = cellSize;
            this.cellCount = cellCount;
            snake = new Snake();
            food = new Food(cellCount, snake.Body);
            Raylib.InitAudioDevice();

            try { eatSound = Raylib.LoadSound("/Users/mac/Desktop/ArcadePlatform-master 2/Assets/snake/Sounds/eat.wav"); } catch { }
            try { hitSound = Raylib.LoadSound("/Users/mac/Desktop/ArcadePlatform-master 2/Assets/snake/Sounds/hit.wav"); } catch { }
        }

        ~SnakeGame() {
            try { Raylib.UnloadSound(eatSound); } catch {}
            try { Raylib.UnloadSound(hitSound); } catch {}
            try { Raylib.CloseAudioDevice(); } catch {}
        }

        public void Draw() {
            food.Draw(offset, cellSize);
            snake.Draw(offset, cellSize);
        }

        public void Update() {
            if (!running) return;
            snake.Update();
            CheckCollisionWithFood();
            CheckCollisionWithEdges();
            CheckCollisionWithTail();
        }

        private void CheckCollisionWithFood() {
            if (Vector2Equals(snake.Head, food.Position)) {
                food.Position = food.GenerateRandomPos(snake.Body);
                snake.AddSegment();
                Score++;
                try { Raylib.SetSoundVolume(eatSound, 0.2f); Raylib.PlaySound(eatSound); } catch {}
            }
        }

        private bool Vector2Equals(Vector2 a, Vector2 b) => a.X == b.X && a.Y == b.Y;

        private void CheckCollisionWithEdges() {
            var head = snake.Head;
            if (head.X == cellCount || head.X == -1 || head.Y == cellCount || head.Y == -1) {
                GameOver();
            }
        }

        private void CheckCollisionWithTail() {
            var head = snake.Head;
            for (int i = 1; i < snake.Body.Count; i++) {
                if (snake.Body[i].Equals(head)) { GameOver(); break; }
            }
        }

        private void GameOver() {
            try { Raylib.PlaySound(hitSound); } catch {}
            snake.Reset();
            food.Position = food.GenerateRandomPos(snake.Body);
            running = false;
            Score = 0;
        }

        public void HandleInput() {
            if (Raylib.IsKeyPressed(KeyboardKey.Up) && snake.Direction.Y != 1) { snake.Direction = new Vector2(0, -1); running = true; }
            if (Raylib.IsKeyPressed(KeyboardKey.Down) && snake.Direction.Y != -1) { snake.Direction = new Vector2(0, 1); running = true; }
            if (Raylib.IsKeyPressed(KeyboardKey.Left) && snake.Direction.X != 1) { snake.Direction = new Vector2(-1, 0); running = true; }
            if (Raylib.IsKeyPressed(KeyboardKey.Right) && snake.Direction.X != -1) { snake.Direction = new Vector2(1, 0); running = true; }
        }
        
        public class Snake {
            public List<Vector2> Body = new List<Vector2>();
            public Vector2 Direction = new Vector2(1,0);
            public Vector2 Head => Body.Count>0 ? Body[0] : new Vector2(0,0);
            private bool addSegment = false;

            public Snake() { Reset(); }

            public void Reset() {
                Body.Clear();
                Body.Add(new Vector2(5,5));
                Body.Add(new Vector2(4,5));
                Body.Add(new Vector2(3,5));
                Direction = new Vector2(1,0);
                addSegment = false;
            }

            public void AddSegment() { addSegment = true; }

            public void Update() {
                Vector2 newHead = new Vector2(Head.X + Direction.X, Head.Y + Direction.Y);
                Body.Insert(0, newHead);
                if (!addSegment) Body.RemoveAt(Body.Count - 1);
                addSegment = false;
            }

            public void Draw(int offset = 50, int cellSize = 20) {
                for (int i = 0; i < Body.Count; i++) {
                    var pos = Body[i];
                    Color c = (i==0) ? new Color(38,93,65,255) : new Color(75,163,103,255);
                    Raylib.DrawRectangle((int)(offset + pos.X * cellSize), (int)(offset + pos.Y * cellSize), cellSize, cellSize, c);
                }
            }
        }

        public class Food {
            private int cellCount;
            public Vector2 Position;
            private List<Vector2> occupied;

            public Food(int cellCount, List<Vector2> snakeBody) {
                this.cellCount = cellCount;
                this.occupied = snakeBody;
                Position = GenerateRandomPos(occupied);
            }

            public Vector2 GenerateRandomPos(List<Vector2> occupied) {
                var rand = new System.Random();
                Vector2 pos;
                do {
                    pos = new Vector2(rand.Next(0, cellCount), rand.Next(0, cellCount));
                } while (occupied.Exists(v => v.Equals(pos)));
                return pos;
            }

            public void Draw(int offset = 50, int cellSize = 20) {
                Raylib.DrawRectangle((int)(offset + Position.X * cellSize), (int)(offset + Position.Y * cellSize), cellSize, cellSize, new Color(255, 37, 131, 255));
            }
        }
    }
}

