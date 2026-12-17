using System;

public class Ship : Entity, IScreenWrappable
{
    private static readonly Vector2D[] ShipVertices = { new(0, -15), new(10, 12), new(0, 7), new(-10, 12) };
    private readonly Vector2D startPosition;
    private float _acceleration = 450f;
    private float _maxSpeed = 350f;
    private float _bulletSpeed = 600f;
    private float _invulnerabilityTimer;
    const float _rotationSpeed = 4.5f;

    public int Lives { get; private set; } = 3;
    public bool IsInvulnerable => _invulnerabilityTimer > 0f;

    public Ship(Vector2D startPosition)
    {
        BoundingRadius = 12f;
        LocalVertices = ShipVertices;
        Position = startPosition;
        this.startPosition = startPosition;
    }

    public override void OnCollision(ICollidable other)
    {
        if (IsInvulnerable)
            return;
        if (other is Asteroid || other is Bullet)
        {
            Lives--;
            if (Lives <= 0)
                IsAlive = false;
            else
                Respawn();
        }
    }

    private void Respawn()
    {
        Velocity = Vector2D.Zero;
        Position = startPosition;
        _invulnerabilityTimer = 2.5f;
    }

    public void RotateLeft(float dt)
    {
        Rotation -= _rotationSpeed * dt;
    }
    public void RotateRight(float dt)
    {
        Rotation += _rotationSpeed * dt;
    }
    public void ApplyThrust(float dt)
    {
        Vector2D forward = Vector2D.UnitY.Rotate(Rotation);

        Velocity += forward * _acceleration * dt;
        Velocity = Velocity.ClampMagnitude(_maxSpeed);
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        float damping = Math.Max(0f, 1f - 3f * deltaTime); //3f - коэффицент трения
        Velocity *= damping;
        if (_invulnerabilityTimer > 0f)
            _invulnerabilityTimer -= deltaTime;
    }
    public Bullet Shoot()
    {
        Vector2D forward = Vector2D.UnitY.Rotate(Rotation);
        Vector2D spawnPos = Position + forward * (BoundingRadius + 6f);
        return new Bullet(spawnPos, Velocity + forward * _bulletSpeed, Rotation);
    }
}