// ============================================================
// Práctica 1: Animación con Lerp en C#
// Tools Development — Pixar Animation Studios (educativo)
// ============================================================
using System;
using System.Threading;

class AnimacionLerp
{
//Cosntantes de configuración de la animacion
 const int ANCHO_CONSOLA = 80; //Columnas de la consola
 const int ALTO_CONSOLA = 25; //Filas de la consola
 const int FPS = 24; //Fotogramas por segundo
 const int DURACION_SEG = 3; //Duración total en segundos
 const string PERSONAJE = "★";

 // Matemática pura
 static float Lerp(float a, float b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return a + t * (b - a);
    }
// Funciones de posición
static int CalcularPosicionX(float t)
    {
        return (int)Lerp(0f, ANCHO_CONSOLA - 2f, t);
    }
    static int CalcularPosicionY(float t)
    {
        return (int)Lerp(0f, ALTO_CONSOLA - 2f, t);
    }
// Bucle principal
static void Main(string[] args)
    {
        Console.CursorVisible = false;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Práctica 1 - Animación Lerp";

        int intervaloMs = 1000 / FPS;
        int tiempoTotalMs = DURACION_SEG * 1000;
        DateTime inicio = DateTime.Now;

        while (true)
        {
            double ms = (DateTime.Now - inicio).TotalMilliseconds;
            float t = (float)(ms / tiempoTotalMs);
            if (t >= 1.0f) break;

            int posX = CalcularPosicionX(t);
            int posY = CalcularPosicionY(t);

            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"t={t:F3} X={posX,3} Y={posY,2}");
            Console.SetCursorPosition(posX, posY);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(PERSONAJE);
            Console.ResetColor();

            Thread.Sleep(intervaloMs);
        }
         Console.Clear();
         Console.SetCursorPosition(30, 12);
         Console.ForegroundColor = ConsoleColor.Green;
         Console.WriteLine("¡Animación completada! ✓");
         Console.ResetColor();
         Console.ReadKey();
    }
}