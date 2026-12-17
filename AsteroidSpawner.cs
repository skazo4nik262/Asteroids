using System;
using System.Collections.Generic;
using static Asteroid;

public class AsteroidSpawner
{
    private readonly Random rnd;
    private readonly float screenWidth;
    private readonly float screenHeight;

    public AsteroidSpawner(Random rnd, float screenWidth, float screenHeight)
    {
        this.rnd = rnd;
        this.screenWidth = screenWidth;
        this.screenHeight = screenHeight;
    }

    public List<Asteroid> SpawnWave(int waveNumber, Vector2D safePosition)
    {
        int count = Math.Min(3 + waveNumber, 12);
        Vector2D pos = Vector2D.Zero;
        List<Asteroid> result = new List<Asteroid>(count);
        for (int i = 0; i < count; i++)
        {
            do
            {
                pos = new Vector2D((float)(rnd.NextDouble() * screenWidth), (float)(rnd.NextDouble() * screenHeight));
            }
            while ((pos - safePosition).LengthSquared < 180f * 180f);

            float angle = (float)(rnd.NextDouble() * 2.0 * Math.PI);
            float speed = 60f + (float)rnd.NextDouble() * 50f;
            Vector2D vel = Vector2D.UnitY.Rotate(angle) * speed;
            result.Add(new Asteroid(rnd, pos, vel, AsteroidSize.Large));
        }
        return result;
    }

    public List<Asteroid> SpawnFragments(Asteroid destroyed)
    {
        List<Asteroid> fragments = new List<Asteroid>(2);
        AsteroidSize newSize;
        if (destroyed.Size == AsteroidSize.Small) return new List<Asteroid>();
        else
        {
            if (destroyed.Size == AsteroidSize.Large) newSize = AsteroidSize.Medium;
            else newSize = AsteroidSize.Small;
        }
        for (int i = 0; i < 2; i++)
        {
            float angleOffset = (i == 0 ? -0.6f : 0.6f) + (float)(rnd.NextDouble() * 0.3 - 0.15);
            Vector2D newVel = destroyed.Velocity.Rotate(angleOffset) * 1.3f;
            if (newVel.LengthSquared < 2500f) newVel = Vector2D.UnitY.Rotate((float)(rnd.NextDouble() * 2.0 * Math.PI)) * 90f;
            Vector2D offset = Vector2D.UnitY.Rotate(angleOffset) * 10f;
            fragments.Add(new Asteroid(rnd, destroyed.Position + offset, newVel, newSize));
        }
        return fragments;
    }
}