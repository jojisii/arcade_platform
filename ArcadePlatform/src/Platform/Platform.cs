using System;
using System.Collections.Generic;
using Raylib_cs;
using System.Numerics;

namespace ArcadePlatform {
    public enum GamePlatform { NONE, SNAKE, PINGPONG }

    public class Platform {
        const int SCREEN_WIDTH = 800;
        const int SCREEN_HEIGHT = 600;
        const string WINDOW_TITLE = "Arcade Platform";

        private GamePlatform currentGame = GamePlatform.NONE;
        
        static readonly Color COLOR_DARK = new Color(121, 50, 230, 255);
        static readonly Color COLOR_BG = new Color(211, 153, 207, 255);
        static readonly Color COLOR_BTN_ALT = new Color(70, 20, 87, 150);
        static readonly Color COLOR_BTN = new Color(132, 106, 187, 90);
        static readonly Color COLOR_RED = new Color(255, 37, 131, 150);
        static readonly Color WHITE = new Color(255, 255, 255, 255);


        public void Run() {
            Raylib.InitWindow(SCREEN_WIDTH, SCREEN_HEIGHT, WINDOW_TITLE);
            Raylib.SetTargetFPS(60);

            while (!Raylib.WindowShouldClose()) {
                if (currentGame == GamePlatform.NONE) {
                    ShowMenu();
                } else {
                    RunGame(currentGame);
                    currentGame = GamePlatform.NONE;
                    if (Raylib.IsWindowReady()) {
                        Raylib.CloseWindow();
                    }
                    Raylib.InitWindow(SCREEN_WIDTH, SCREEN_HEIGHT, WINDOW_TITLE);
                    Raylib.SetTargetFPS(60);
                }
            }

            Raylib.CloseWindow();
        }

        private void ShowMenu() {
            var buttons = new List<(Rectangle rect, string text, Color color, Color hoverColor, GamePlatform game)> {
                (new Rectangle(SCREEN_WIDTH/2 - 150, 150, 300, 60), "Snake", COLOR_BTN, COLOR_BTN_ALT, GamePlatform.SNAKE),
                (new Rectangle(SCREEN_WIDTH/2 - 150, 250, 300, 60), "PING PONG", COLOR_BTN, COLOR_BTN_ALT, GamePlatform.PINGPONG),
                (new Rectangle(SCREEN_WIDTH/2 - 150, 350, 300, 60), "Exit", COLOR_RED, new Color(255, 12, 120), GamePlatform.NONE)
            };

            while (!Raylib.WindowShouldClose() && currentGame == GamePlatform.NONE) {
                Vector2 mouse = Raylib.GetMousePosition(); 
                if (Raylib.IsMouseButtonPressed(MouseButton.Left)) {
                    foreach (var btn in buttons) {
                        if (Raylib.CheckCollisionPointRec(mouse, btn.rect)) {
                            if (btn.game == GamePlatform.NONE) {
                                Raylib.CloseWindow();
                                return;
                            } else {
                                currentGame = btn.game;
                                break;
                            }
                        }
                    }
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(COLOR_BG);
                Raylib.DrawText("ARCADE PLATFORM", SCREEN_WIDTH/2 - 200, 50, 40, COLOR_DARK);

                foreach (var btn in buttons) {
                    bool isHovered = Raylib.CheckCollisionPointRec(mouse, btn.rect);
                    Raylib.DrawRectangleRec(btn.rect, isHovered ? btn.hoverColor : btn.color);

                    int textWidth = Raylib.MeasureText(btn.text, 24);
                    int textX = (int)(btn.rect.X + (btn.rect.Width - textWidth) / 2);
                    Raylib.DrawText(btn.text, textX, (int)btn.rect.Y + 15, 24, WHITE);
                }

                Raylib.EndDrawing();
            }
        }

        private void RunGame(GamePlatform game) {
            switch (game) {
                case GamePlatform.SNAKE:
                    ArcadePlatform.Snake.SnakeRun.RunSnakeGame();
                    break;
                case GamePlatform.PINGPONG:
                    ArcadePlatform.PingPong.PingpongRun.RunPingPongGame();
                    break;
            }
        }
    }
}
