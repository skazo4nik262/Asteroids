using System;
public class Asteroid : Entity, IScreenWrappable
{
    private float _angularVelocity;

    public Asteroid(Random rnd, Vector2D position, Vector2D velocity, AsteroidSize size)
    {
        Size = size;
        Position = position;
        Velocity = velocity;
        if (size is AsteroidSize.Large) BoundingRadius = 40f;
        else if (size is AsteroidSize.Medium) BoundingRadius = 22f;
        else if (size is AsteroidSize.Small) BoundingRadius = 12f;
        _angularVelocity = (float)(rnd.NextDouble() * 2.0 - 1.0) * 1.5f;
        LocalVertices = GenerateVerices(10, BoundingRadius, rnd);
    }

    public AsteroidSize Size { get; private set; }

    private static Vector2D[] GenerateVerices(int count, float baseRadius, Random rnd)
    {
        Vector2D[] vertices = new Vector2D[count];
        float angleStep = (float)(2.0 * Math.PI / count);

        for (int i = 0; i < count; i++)
        {
            float angle = i * angleStep;
            float radius = baseRadius * (0.75f + (float)rnd.NextDouble() * 0.4f);
            vertices[i] = Vector2D.UnitY.Rotate(angle) * radius;
        }

        return vertices;
    }

    public override void OnCollision(ICollidable other)
    {
        if (other is Ship || other is Bullet)
            IsAlive = false;
        else if (other is Asteroid)
        {
            Vector2D diff = Position - other.Position;
            Vector2D normal = diff.Normalize();
            float dist = diff.Length;
            float minDist = BoundingRadius + other.BoundingRadius;
            if (dist < minDist && dist > 1e-5f)
            {
                float overlap = (minDist - dist) * 0.5f;
                Position += normal * overlap;
            }

            float velAlongNormal = Vector2D.Dot(Velocity, normal);
            if (velAlongNormal < 0f)
                Velocity -= 2f * velAlongNormal * normal;
        }
    }
    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        Rotation += _angularVelocity * deltaTime;
    }

    public enum AsteroidSize { Large, Medium, Small }
}