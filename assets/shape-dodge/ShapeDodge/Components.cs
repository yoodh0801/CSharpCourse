using ConsoleEngine;

// 오브젝트 위치(왼쪽 위 칸)부터 모양을 그린다. 엔진 CharRenderer의 여러 칸 판
class ShapeRenderer : Component
{
    public ShapeRenderer(Shape shape)
    {
        Shape = shape;
    }

    public Shape Shape { get; }

    public override void Render(Screen screen)
    {
        int left = (int)MathF.Floor(Owner.X);    // BoxCollider.Bounds와 같은 내림
        int top = (int)MathF.Floor(Owner.Y);
        for (int y = 0; y < Shape.Height; y++)
            for (int x = 0; x < Shape.Width; x++)
                if (Shape.IsFilled(x, y)) screen.Draw(left + x, top + y, Shape.GetChar(x, y));
    }
}

// 판 밖으로 완전히 나가면 스스로 지운다.
// 장애물은 가장자리 바로 바깥에서 태어나므로, 태어난 자리에서 지워지지 않게 1칸 여유를 둔다
class DestroyOutside : Component
{
    private readonly int _width;
    private readonly int _height;

    public DestroyOutside(int width, int height)
    {
        _width = width;
        _height = height;
    }

    public override void Update(float deltaTime)
    {
        if (Owner.X > Arena.Width + 1 || Owner.X + _width < -1
            || Owner.Y > Arena.Height + 1 || Owner.Y + _height < -1)
            Owner.Destroy();
    }
}

// 플레이어가 장애물에 닿으면 게임 오버.
// World는 바깥 사각형(Box)끼리만 비교하므로, 여기서 채워진 칸이 정말 겹쳤는지 한 번 더 확인한다
class PlayerHit : Component, ICollisionListener
{
    private readonly PlayScene _scene;

    public PlayerHit(PlayScene scene)
    {
        _scene = scene;
    }

    public void OnCollision(GameObject other)
    {
        if (other.Name != "obstacle") return;
        ShapeRenderer? mine = Owner.GetComponent<ShapeRenderer>();
        ShapeRenderer? theirs = other.GetComponent<ShapeRenderer>();
        if (mine == null || theirs == null) return;
        if (Shape.CellsOverlap(mine.Shape, Cell(Owner.X), Cell(Owner.Y),
                               theirs.Shape, Cell(other.X), Cell(other.Y)))
            _scene.GameOver();
    }

    private static int Cell(float value)
    {
        return (int)MathF.Floor(value);
    }
}

// 플레이어를 (dx, dy)칸 옮기는 명령
class MoveCommand : ICommand
{
    private readonly PlayScene _scene;
    private readonly int _dx;
    private readonly int _dy;

    public MoveCommand(PlayScene scene, int dx, int dy)
    {
        _scene = scene;
        _dx = dx;
        _dy = dy;
    }

    public void Execute()
    {
        _scene.MovePlayer(_dx, _dy);
    }
}
