using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace digitnumbers234
{




    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Insert size (odd number ):");
            int size = int.Parse(Console.ReadLine());

            Console.WriteLine("Which number  (0-9)?");
            int number = int.Parse(Console.ReadLine());

            Console.Clear();

            int x = 5;
            int y = 5;

            switch (number)
            {
                case 0: Draw0(x, y, size); break;
                case 1: Draw1(x, y, size); break;
                case 2: Draw2(x, y, size); break;
                case 3: Draw3(x, y, size); break;
                case 4: Draw4(x, y, size); break;
                case 5: Draw5(x, y, size); break;
                case 6: Draw6(x, y, size); break;
                case 7: Draw7(x, y, size); break;
                case 8: Draw8(x, y, size); break;
                case 9: Draw9(x, y, size); break;
                default:
                    Console.WriteLine("Invalid number! Please choose 0-9.");
                    break;
            }

            Console.SetCursorPosition(0, y + size + 2);
        }

        static void DrawRectangle(int x, int y, int width, int height)
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (x + i >= 0 && y + j >= 0 && x + i < Console.WindowWidth && y + j < Console.WindowHeight)
                    {
                        Console.SetCursorPosition(x + i, y + j);
                        Console.Write("█");
                    }
                }
            }
        }

        static void Draw0(int x, int y, int size)
        {
            DrawRectangle(x, y, 1, size);
            DrawRectangle(x + size - 1, y, 1, size);
            DrawRectangle(x, y, size, 1);
            DrawRectangle(x, y + size - 1, size, 1);
        }

        static void Draw1(int x, int y, int size)
        {
            DrawRectangle(x + size - 1, y, 1, size);
        }

        static void Draw2(int x, int y, int size)
        {
            int half = size / 2;
            DrawRectangle(x, y, size, 1);
            DrawRectangle(x + size - 1, y, 1, half);
            DrawRectangle(x, y + half, size, 1);
            DrawRectangle(x, y + half, 1, half);
            DrawRectangle(x, y + size - 1, size, 1);
        }

        static void Draw3(int x, int y, int size)
        {
            int half = size / 2;
            DrawRectangle(x, y, size, 1);
            DrawRectangle(x, y + half, size, 1);
            DrawRectangle(x, y + size - 1, size, 1);
            DrawRectangle(x + size - 1, y, 1, size);
        }

        static void Draw4(int x, int y, int size)
        {
            int half = size / 2;
            DrawRectangle(x, y, 1, half);
            DrawRectangle(x + size - 1, y, 1, size);
            DrawRectangle(x, y + half, size, 1);
        }

        static void Draw5(int x, int y, int size)
        {
            int half = size / 2;
            DrawRectangle(x, y, size, 1);
            DrawRectangle(x, y, 1, half);
            DrawRectangle(x, y + half, size, 1);
            DrawRectangle(x + size - 1, y + half, 1, half + 1);
            DrawRectangle(x, y + size - 1, size, 1);
        }

        static void Draw6(int x, int y, int size)
        {
            int half = size / 2;
            DrawRectangle(x, y, 1, size);
            DrawRectangle(x, y, size, 1);
            DrawRectangle(x, y + half, size, 1);
            DrawRectangle(x + size - 1, y + half, 1, half);
            DrawRectangle(x, y + size - 1, size, 1);
        }

        static void Draw7(int x, int y, int size)
        {
            DrawRectangle(x, y, size, 1);
            DrawRectangle(x + size - 1, y, 1, size);
        }

        static void Draw8(int x, int y, int size)
        {
            int half = size / 2;
            DrawRectangle(x, y, 1, size);
            DrawRectangle(x + size - 1, y, 1, size);
            DrawRectangle(x, y, size, 1);
            DrawRectangle(x, y + half, size, 1);
            DrawRectangle(x, y + size - 1, size, 1);
        }

        static void Draw9(int x, int y, int size)
        {
            int half = size / 2;
            DrawRectangle(x, y, 1, half);
            DrawRectangle(x + size - 1, y, 1, size);
            DrawRectangle(x, y, size, 1);
            DrawRectangle(x, y + half, size, 1);
            DrawRectangle(x, y + size - 1, size, 1);
        }
    }
}
