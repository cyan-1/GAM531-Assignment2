using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    public struct Vector3
    {
        public float X;
        public float Y;
        public float Z;
        public Vector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        public static Vector3 operator +(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }
        public static Vector3 operator -(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }
        public static Vector3 operator *(Vector3 v, float scalar)
        {
            return new Vector3(v.X * scalar, v.Y * scalar, v.Z * scalar);
        }
        public static Vector3 operator /(Vector3 v, float scalar)
        {
            return new Vector3(v.X / scalar, v.Y / scalar, v.Z / scalar);
        }
        public static float Dot(Vector3 a, Vector3 b)
        {
            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }
        public static Vector3 Cross(Vector3 a, Vector3 b)
        {
            return new Vector3(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X
            );
        }

        public override string ToString() => $"({X}, {Y}, {Z})";
    }

    public struct Matrix4
    {
        private float[,] elements;
        public Matrix4(bool identity = false)
        {
            elements = new float[4, 4];

            if (identity)
            {
                for (int i = 0; i < 4; i++) elements[i, i] = 1f;
            }
        }

        public static Matrix4 identify()
        {
            return new Matrix4(true);
        }

        public static Matrix4 scale(float sx, float sy, float sz)
        {
            var result = new Matrix4(true);
            result.elements[0, 0] = sx;
            result.elements[1, 1] = sy;
            result.elements[2, 2] = sz;
            return result;
        }

        public static Matrix4 rotateY(float r)
        {
            var result = identify();
            result.elements[0, 0] = (float)Math.Cos(r);
            result.elements[0, 2] = (float)Math.Sin(r);
            result.elements[2, 0] = -(float)Math.Sin(r);
            result.elements[2, 2] = (float)Math.Cos(r);
            return result;
        }

        public static Matrix4 operator *(Matrix4 a, Matrix4 b)
        {
            Matrix4 result = new Matrix4();
            result.elements = new float[4,4];
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    for (int k = 0; k < 4; k++)
                    {
                        result.elements[row, col] += a.elements[row, k] * b.elements[k, col];
                    }
                }
            }
            return result;
        }

        public Vector3 multiplyVector(Vector3 v)
        {
            float x = elements[0, 0] * v.X + elements[0, 1] * v.Y + elements[0, 2] * v.Z + elements[0, 3] * 1;
            float y = elements[1, 0] * v.X + elements[1, 1] * v.Y + elements[1, 2] * v.Z + elements[1, 3] * 1;
            float z = elements[2, 0] * v.X + elements[2, 1] * v.Y + elements[2, 2] * v.Z + elements[2, 3] * 1;

            return new Vector3(x, y, z);
        }
    }
}
