public class ScreenWrapSystem
{
    public void Wrap(IScreenWrappable target, float width, float height)
    {
        float x = target.Position.X;
        float y = target.Position.Y;
        bool wrapped = false;
        if (x < 0f) { x += width; wrapped = true; }
        else if (x > width) { x -= width; wrapped = true; }

        if (y < 0f) { y += height; wrapped = true; }
        else if (y > height) { y -= height; wrapped = true; }

        if (wrapped)
            target.Position = new Vector2D(x,y);
    }
}