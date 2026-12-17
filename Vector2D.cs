using System;

public struct Vector2D
{
    public readonly float X;
    public readonly float Y;
    public static readonly Vector2D Zero = new(0f, 0f);
    public static readonly Vector2D UnitY = new(0f, -1f);
    public float Length { get { return (float)Math.Sqrt(LengthSquared); } }
    public float LengthSquared { get { return (float)(X * X + Y * Y); } }

    public static Vector2D operator +(Vector2D a, Vector2D b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector2D operator -(Vector2D a, Vector2D b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector2D operator *(Vector2D v, float scalar) => new(v.X * scalar, v.Y * scalar);
    public static Vector2D operator *(float scalar, Vector2D v) => new(v.X * scalar, v.Y * scalar);


    public Vector2D(float x, float y)
    {
        X = x;
        Y = y;
    }

    public Vector2D Normalize()
    {
        float L = Length;
        if (L < 1e-6f)
            return Zero;
        return new Vector2D(X / L, Y / L);
    }

    public Vector2D Rotate(float radians)
    {
        float cos = (float)Math.Cos(radians);
        float sin = (float)Math.Sin(radians);
        float xRotated = (float)(X * cos - Y * sin);
        float yRotated = (float)(X * sin + Y * cos);
        return new Vector2D(xRotated, yRotated);
    }

    public Vector2D ClampMagnitude(float maxLength)
    {
        if (LengthSquared > maxLength * maxLength)
            return Normalize() * maxLength;
        return this;
    }

    public static float Dot(Vector2D a, Vector2D b) => a.X * b.X + a.Y * b.Y;

    public static float Cross(Vector2D a, Vector2D b) => a.X * b.Y - a.Y * b.X;
}