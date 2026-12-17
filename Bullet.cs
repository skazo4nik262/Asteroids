public class Bullet : Entity
{
    private float _lifeTime = 2f;
    private static readonly Vector2D[] BulletVertices = { new(0, -4), new(3, 0), new(0, 4), new(-3, 0) };

    public Bullet(Vector2D position, Vector2D velocity, float rotation)
    {
        LocalVertices = BulletVertices;
        Position = position;
        Velocity = velocity;
        Rotation = rotation;
        BoundingRadius = 3f;
    }

    public override void OnCollision(ICollidable other)
    {
        if (other is Bullet)
            return;
        IsAlive = false;
    }
    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        _lifeTime -= deltaTime;
        if (_lifeTime < 0)
            IsAlive = false;
    }
}