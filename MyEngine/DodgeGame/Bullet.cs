class Bullet
{
    public int X;
    public float Y;
    public bool IsCharged; // true면 관통(풀차지) 탄환

    public Bullet(int x, float y, bool isCharged)
    {
        X = x;
        Y = y;
        IsCharged = isCharged;
    }
}