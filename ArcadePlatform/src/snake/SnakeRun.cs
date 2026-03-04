using Raylib_cs;
using System;

namespace ArcadePlatform.Snake {
    public static class SnakeRun {
        public static void RunSnakeGame() {
            if (Raylib.IsWindowReady()) Raylib.CloseWindow();

            int offset = 80;
            int cellSize = 20;
            int cellCount = 30;

            Raylib.InitWindow(offset*2 + cellSize*cellCount, offset*2 + cellSize*cellCount, "Snake Game");
            Raylib.SetTargetFPS(60);
            float speed = 0.1f;
            var game = new SnakeGame(offset, cellSize, cellCount);

            double lastTime = Raylib.GetTime();
            while (!Raylib.WindowShouldClose()) {
                double now = Raylib.GetTime();
                if (now - lastTime >= speed) {
                    game.Update();
                    lastTime = now;
                }
                game.HandleInput();

                if (Raylib.IsKeyPressed(KeyboardKey.Escape)) break;

                Raylib.BeginDrawing();
                Raylib.ClearBackground(new Color(211, 153, 207, 255));
                Raylib.DrawRectangleLinesEx(new Rectangle(offset-5, offset-5, cellSize*cellCount+10, cellSize*cellCount+10), 5, new Color(43,51,24,255));

                Raylib.DrawText("Snake Game", offset, 20, 40, new Color(43, 51, 24, 255));
                
                string scoreText = $"SCORE: {game.Score}";
                int textWidth = Raylib.MeasureText(scoreText, 40);
                int screenWidth = offset * 2 + cellSize * cellCount;

                Raylib.DrawText(scoreText, screenWidth - offset - textWidth, 20, 40, new Color(43, 51, 24, 255));
                Raylib.DrawText("Press ESC to return to menu", offset + 10, offset + cellSize*cellCount + 30, 20, new Color(43,51,24,255));
                game.Draw();
                Raylib.EndDrawing();
            }
        }
    }
}