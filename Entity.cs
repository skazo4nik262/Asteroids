public abstract class Entity : IUpdatable, IRenderable, ICollidable
{
    public Vector2D Position {get; set;}
    public Vector2D Velocity {get; protected set;}

    public float Rotation {get; protected set;}

    public float BoundingRadius {get; protected set;}
    public bool IsAlive {get; protected set;} = true;
    public Vector2D[] LocalVertices {get; protected set;}

    public abstract void OnCollision(ICollidable other);

    public virtual void Update(float deltaTime)
    {
        Position += Velocity * deltaTime;
    }
}
