public class Platform
{
    public int X;
    public int Y;
    public int Width;

    public Platform(int x, int y, int width)
    {
        X = x;
        Y = y;
        Width = width;
    }

    public bool ContainsX(int x)
    {
        return x >= X && x < X + Width;
    }
}
