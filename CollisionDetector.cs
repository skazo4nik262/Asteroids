using System.Collections.Generic;

public class CollisionDetector
{
    public bool CheckCollision(ICollidable a, ICollidable b)
    {
        if (!a.IsAlive || !b.IsAlive) return false;

        float radiusSum = (a.BoundingRadius + b.BoundingRadius) * 1.2f;
        if ((a.Position - b.Position).LengthSquared > radiusSum * radiusSum)
            return false;
        if (a.LocalVertices == null || b.LocalVertices == null) return true;

        Vector2D[] polyA = GetWorldVertices(a);
        Vector2D[] polyB = GetWorldVertices(b);
        return PolygonsIntersect(polyA, polyB);
    }

    public static Vector2D[] GetWorldVertices(ICollidable obj)
    {
        Vector2D[] local = obj.LocalVertices;
        Vector2D[] world = new Vector2D[obj.LocalVertices.Length];
        for (int i = 0; i < local.Length; i++)
        {
            world[i] = obj.Position + local[i].Rotate(obj.Rotation);
        }
        return world;
    }

    public bool PolygonsIntersect(Vector2D[] polyA, Vector2D[] polyB)
    {
        for (int i = 0; i < polyA.Length; i++)
        {
            for (int j = 0; j < polyB.Length; j++)
            {
                if (SegmentIntersect(polyA[i], polyA[(i + 1) % polyA.Length], polyB[j], polyB[(j + 1) % polyB.Length]))
                    return true;
            }
        }
        return IsPointInPolygon(polyA[0], polyB) || IsPointInPolygon(polyB[0], polyA);
    }

    private bool SegmentIntersect(Vector2D p1, Vector2D p2, Vector2D q1, Vector2D q2)
    {
        float d1 = Vector2D.Cross(p2 - p1, q1 - p1);
        float d2 = Vector2D.Cross(p2 - p1, q2 - p1);
        float d3 = Vector2D.Cross(q2 - q1, p1 - q1);
        float d4 = Vector2D.Cross(q2 - q1, p2 - q1);

        return ((d1 > 0f && d2 < 0f) || (d1 < 0f && d2 > 0f)) && ((d3 > 0f && d4 < 0f) || (d3 < 0f && d4 > 0f));
    }
    private bool IsPointInPolygon(Vector2D point, Vector2D[] polygon)
    {
        bool inside = false;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            bool intersectY = (polygon[i].Y > point.Y) != (polygon[j].Y > point.Y);
            if (intersectY)
            {
                float intersectX = (polygon[j].X - polygon[i].X) * (point.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) + polygon[i].X;
                if (point.X < intersectX)
                    inside = !inside;
            }
        }
        return inside;
    }

    public void ResolveAll<T>(IList<T> entities) where T : ICollidable
    {
        for (int i = 0; i < entities.Count; i++)
        {
            for (int j = i + 1; j < entities.Count; j++)
            {
                ICollidable a = entities[i];
                ICollidable b = entities[j];
                if (CheckCollision(a, b))
                {
                    a.OnCollision(b);
                    b.OnCollision(a);
                }
            }
        }
    }
}