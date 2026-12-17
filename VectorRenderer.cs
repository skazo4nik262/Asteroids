using System;
using System.Drawing;
using System.Drawing.Drawing2D;

public class VectorRenderer : IDisposable
{
    private readonly Pen _shipPen = new Pen(Color.Cyan, 2f);
    private readonly Pen _thrustPen = new Pen(Color.OrangeRed, 2f);
    private readonly Pen _asteroidPen = new Pen(Color.LightGray, 1.5f);
    private readonly Pen _bulletPen = new Pen(Color.Yellow, 2f);
    private readonly Font _hudFont = new Font("Consolas", 14f, FontStyle.Bold);
    private readonly Font _gameOverFont = new Font("Consolas", 32f, FontStyle.Bold);
    private readonly Brush _hudBrush = new SolidBrush(Color.White);
    private static readonly PointF[] FlamePolygon = { new(-5f, 11f), new(0f, 22f), new(5f, 11f) };

    public void Dispose()
    {
        _shipPen.Dispose();
        _thrustPen.Dispose();
        _asteroidPen.Dispose();
        _bulletPen.Dispose();
        _hudFont.Dispose();
        _gameOverFont.Dispose();
        _hudBrush.Dispose();
    }

    public static PointF[] ToPointArray(Vector2D[] vertices)
    {
        PointF[] points = new PointF[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            points[i] = new PointF(vertices[i].X, vertices[i].Y);
        }
        return points;
    }

    public void Render(Graphics g, GameEngine engine, float width, float height)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(12, 14, 20));

        for (int i = 0; i < engine.Entities.Count; i++)
        {
            Entity entity = engine.Entities[i];
            if (!entity.IsAlive || entity.LocalVertices == null) continue;

            if (entity is Ship ship && ship.IsInvulnerable && (Environment.TickCount / 100) % 2 == 0)
                continue;

            Pen pen = entity is Ship ? _shipPen : entity is Bullet ? _bulletPen : _asteroidPen;

            GraphicsState state = g.Save();
            g.TranslateTransform(entity.Position.X, entity.Position.Y);
            g.RotateTransform(entity.Rotation * 180f / (float)Math.PI);

            g.DrawPolygon(pen, ToPointArray(entity.LocalVertices));

            if (entity is Ship && engine.IsThrusting)
                g.DrawPolygon(_thrustPen, FlamePolygon);

            g.Restore(state);
        }

        string hud = $"SCORE: {engine.Score}    WAVE: {engine.Wave}    LIVES: {engine.PlayerShip.Lives}";
        g.DrawString(hud, _hudFont, _hudBrush, 15f, 15f);

        if (engine.IsGameOver)
        {
            string msg = "GAME OVER\nPress R to Restart";
            SizeF size = g.MeasureString(msg, _gameOverFont);
            g.DrawString(msg, _gameOverFont, _hudBrush, (width - size.Width) / 2f, (height - size.Height) / 2f);
        }
    }
}