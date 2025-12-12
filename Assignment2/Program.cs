using System;
using System.Numerics;

namespace Assignment2
{
    class Program
    {
        static void Main(string[] args)
        {
            Vector3 a = new Vector3(1, 2, 3);
            Vector3 b = new Vector3(4, 5, 6);

            Console.WriteLine("=== VECTOR OPERATIONS ===");
            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"Dot(a,b) = {Vector3.Dot(a, b)}");
            Console.WriteLine($"Cross(a,b) = {Vector3.Cross(a, b)}");

            Console.WriteLine("\n=== MATRIX OPERATIONS ===");

            Matrix4 scale = Matrix4.scale(2, 2, 2);
            Matrix4 rotate = Matrix4.rotateY((float)Math.PI / 4); // 45 degrees

            Matrix4 transform = scale * rotate;

            Vector3 original = new Vector3(1, 0, 1);
            Vector3 transformed = transform.multiplyVector(original);

            Console.WriteLine($"Original Vector: {original}");
            Console.WriteLine($"Scaled + Rotated Vector: {transformed}");

            Console.WriteLine("\nProgram finished successfully.");
        }
    }
}
