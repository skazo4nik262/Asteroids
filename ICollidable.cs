public interface ICollidable
{
    Vector2D Position { get; }
    float Rotation { get; }
    float BoundingRadius { get; }
    Vector2D[] LocalVertices { get; }
    bool IsAlive { get; }
    void OnCollision(ICollidable other);
}