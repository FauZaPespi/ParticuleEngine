/*
 * Today i don't have access to internet, so i decided to make a simple particule engine using raylib in C#
 * Author: FauZaPespi
 * Date: 24.03.2026
 */

using ParticuleEngine.Manager;
using ParticuleEngine.Model;
using ParticuleEngine.Utils;
using Raylib_cs;
using System.Numerics;

namespace ParticuleEngine
{
    internal class Program
    {
        static int height = 800;
        static int width = 500;

        static void Main(string[] args)
        {
            // I create the window 
            Raylib.InitWindow(height, width, "-- Particule Engine v0.0.1 --");

            RenderManager.GetInstance().AddEntity(new Star(WindowHelper.CenterWindow(height, width), 3, Color.White, 100, new Vector2(0, 0.001f)));
            RenderManager.GetInstance().AddEntity(new Star(WindowHelper.CenterWindow(height + 255, width), 3, Color.White, 1, new Vector2(-0.01f, -0.1f)));

            // The main loop of the app
            while (!Raylib.WindowShouldClose())
            {
                // LOGIC
                Star heaviest = (Star)Utils.Math.GetHeaviestStar(RenderManager.GetInstance().GetStars());

                RenderManager.GetInstance().ApplyEffect((s) => {
                    if (s != heaviest && heaviest != null)
                    {
                        Utils.Math.ApplyGravity(heaviest, s);
                    } else
                    {
                        heaviest.Velocity -= heaviest.Velocity;
                    }
                        return true;
                });

                if (Raylib.IsMouseButtonDown(MouseButton.Left))
                {
                    heaviest.Pos = Raylib.GetMousePosition();
                }

                RenderManager.GetInstance().ApplyEffect((s) => { s.Pos += s.Velocity; return true; });


                // DRAWING
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);
                RenderManager.GetInstance().RenderEntites();
                Raylib.EndDrawing();
            }

            // If loop not true close
            Raylib.CloseWindow();
        }
    }
}
