using System;
using System.Collections.Generic;

public class GameEngine
{
    private readonly List<Entity> _entities = new List<Entity>();
    private readonly CollisionDetector _collisionDetector = new CollisionDetector();
    private readonly ScreenWrapSystem _wrapSystem = new ScreenWrapSystem();
    private readonly AsteroidSpawner _spawner;
    private readonly float _width;
    private readonly float _height;
    private float _fireCooldown;
    private const float FireInterval = 0.2f;

    public IReadOnlyList<Entity> Entities => _entities;
    public bool IsThrusting { get; set; }
    public bool IsTurningLeft { get; set; }
    public bool IsTurningRight { get; set; }
    public bool IsFiring { get; set; }
    public int Score { get; private set; }
    public int Wave { get; private set; }
    public bool IsGameOver { get; private set; }
    public Ship PlayerShip { get; private set; }

    public GameEngine(float width, float height, Random rnd)
    {
        _width = width;
        _height = height;
        _spawner = new AsteroidSpawner(rnd, width, height);
        Restart();
    }

    public void Restart()
    {
        Score = 0; Wave = 1; IsGameOver = false; _fireCooldown = 0f;
        _entities.Clear();

        PlayerShip = new Ship(new Vector2D(_width / 2f, _height / 2f));
        _entities.Add(PlayerShip);
        _entities.AddRange(_spawner.SpawnWave(Wave, PlayerShip.Position));
    }

    public void Update(float dt)
    {
        if (IsGameOver) return;
        if (IsTurningLeft) PlayerShip.RotateLeft(dt);
        if (IsTurningRight) PlayerShip.RotateRight(dt);
        if (IsThrusting) PlayerShip.ApplyThrust(dt);
        if (_fireCooldown > 0f) _fireCooldown -= dt;
        if (IsFiring && _fireCooldown <= 0f)
        {
            _entities.Add(PlayerShip.Shoot());
            _fireCooldown = FireInterval;
        }

        for (int i = 0; i < _entities.Count; i++)
        {
            Entity entity = _entities[i];
            entity.Update(dt);
            if (entity is IScreenWrappable wrappable)
                _wrapSystem.Wrap(wrappable, _width, _height);
        }
        _collisionDetector.ResolveAll(_entities);

        List<Asteroid> newFragments = new List<Asteroid>();
        bool hasAsteroids = false;

        for (int i = 0; i < _entities.Count; i++)
        {
            if (_entities[i] is Asteroid asteroid)
            {
                if (!asteroid.IsAlive)
                {
                    Score += asteroid.Size == Asteroid.AsteroidSize.Large ? 20 : asteroid.Size == Asteroid.AsteroidSize.Medium ? 50 : 100;
                    newFragments.AddRange(_spawner.SpawnFragments(asteroid));
                }
                else
                {
                    hasAsteroids = true;
                }
            }
        }
        _entities.RemoveAll(e => !e.IsAlive);
        if (newFragments.Count > 0)
        {
            _entities.AddRange(newFragments);
            hasAsteroids = true;
        }

        if (!PlayerShip.IsAlive)
        {
            IsGameOver = true;
            return;
        }
        if (!hasAsteroids)
        {
            Wave++;
            _entities.AddRange(_spawner.SpawnWave(Wave, PlayerShip.Position));
        }
    }
}