public class Player
{
    public float X;
    public float Y;
    public float VelocityY;
    public bool IsGrounded;

    public Player(float x, float y)
    {
        X = x;
        Y = y;
        VelocityY = 0f;
        IsGrounded = false;
    }
}
