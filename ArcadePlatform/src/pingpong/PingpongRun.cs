using Raylib_cs;

namespace ArcadePlatform.PingPong {
    public static class PingpongRun {
        public static void RunPingPongGame() {
            if (Raylib.IsWindowReady()) Raylib.CloseWindow();

            const int screen_width = 1280;
            const int screen_height = 800;
            Raylib.InitWindow(screen_width, screen_height, "PING PONG");
            Raylib.SetTargetFPS(60);

            var game = new PingpongGame(screen_width, screen_height);
            while (!Raylib.WindowShouldClose()) {
                game.Update();
                if (Raylib.IsKeyPressed(KeyboardKey.Escape)) break;
                Raylib.BeginDrawing();
                game.Draw();
                Raylib.EndDrawing();
            }
        }
    }
}