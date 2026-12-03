using ConsoleEngine;

public class ShapeTests
{
    [Fact]
    public void Size_IsOuterRectangle()
    {
        Assert.Equal(3, Shapes.LBlock.Width);
        Assert.Equal(3, Shapes.LBlock.Height);
        Assert.Equal(8, Shapes.Bar.Width);
        Assert.Equal(1, Shapes.Bar.Height);
    }

    [Fact]
    public void CellsOverlap_BoxesOverlapButCellsDoNot_False()
    {
        // L의 비어 있는 오른쪽 위에 2칸 블록: 바깥 사각형은 겹치지만 채운 칸은 안 겹친다
        Assert.True(new Box(0, 0, 3, 3).Overlaps(new Box(1, 0, 2, 1)));
        Assert.False(Shape.CellsOverlap(Shapes.LBlock, 0, 0, Shapes.Small, 1, 0));
    }

    [Fact]
    public void CellsOverlap_FilledCellTouched_True()
    {
        Assert.True(Shape.CellsOverlap(Shapes.LBlock, 0, 0, Shapes.Small, 0, 0));   // 왼쪽 세로줄
        Assert.True(Shape.CellsOverlap(Shapes.LBlock, 0, 0, Shapes.Small, 1, 2));   // 아래 가로줄
    }

    [Fact]
    public void Renderer_DrawsFilledCellsOnly()
    {
        var world = new World();
        var screen = new Screen(10, 6);
        GameObject obj = world.Add(new GameObject("shape", 2, 1));
        obj.AddComponent(new ShapeRenderer(Shapes.LBlock));
        world.Update(0f);                          // Add한 것은 다음 Update에 합류
        world.Render(screen);
        Assert.Equal('#', screen.GetChar(2, 1));   // 왼쪽 위
        Assert.Equal('#', screen.GetChar(4, 3));   // 오른쪽 아래
        Assert.Equal(' ', screen.GetChar(3, 1));   // 빈칸은 그리지 않는다
    }
}

public class PlaySceneTests
{
    private readonly SceneManager _scenes = new SceneManager();
    private readonly PlayScene _play = new PlayScene();

    public PlaySceneTests()
    {
        _play.SpawnEnabled = false;               // 무작위 장애물 없이 정해 둔 장면만
        _scenes.Push(_play);
        _scenes.Update(0f);                       // 플레이어 합류
    }

    [Fact]
    public void MovePlayer_WholeShapeStaysOnScreen()
    {
        for (int i = 0; i < 100; i++) _play.MovePlayer(-2, -1);
        Assert.Equal(0f, _play.Player.X);
        Assert.Equal(0f, _play.Player.Y);
        for (int i = 0; i < 100; i++) _play.MovePlayer(2, 1);
        Assert.Equal(Arena.Width - Shapes.Player.Width, _play.Player.X);
        Assert.Equal(Arena.Height - Shapes.Player.Height, _play.Player.Y);
    }

    [Fact]
    public void BlockFromRight_HitsWhenCellsMeet()
    {
        float right = _play.Player.X + Shapes.Player.Width;            // 플레이어 오른쪽 끝(반열린)
        GameObject block = _play.AddObstacle(Shapes.Block, Arena.Width, _play.Player.Y, -20f, 0f);
        int frames = 0;
        while (_scenes.Current == _play && frames < 200)
        {
            _scenes.Update(0.05f);                // 프레임마다 1칸
            frames++;
        }
        Assert.IsType<ResultScene>(_scenes.Current);
        Assert.True(MathF.Floor(block.X) < right);                      // 칸이 겹친 프레임에 끝났다
        Assert.True(MathF.Floor(block.X) >= right - 1);                 // 그 전 프레임에는 안 겹쳤다
    }

    [Fact]
    public void PoleInPlayersGap_BoxesOverlap_NoHit()
    {
        // 플레이어 아래 가운데 빈칸에 막대 끝이 들어온다: 상자는 겹치지만 칸은 안 겹친다
        _play.AddObstacle(Shapes.Pole, _play.Player.X + 1, _play.Player.Y + 1, 0f, 0f);
        _scenes.Update(0.05f);
        _scenes.Update(0.05f);
        Assert.Same(_play, _scenes.Current);
    }

    [Fact]
    public void PoleUnderFoot_Hit()
    {
        _play.AddObstacle(Shapes.Pole, _play.Player.X, _play.Player.Y + 1, 0f, 0f);   // 왼발 칸
        _scenes.Update(0.05f);
        _scenes.Update(0.05f);
        Assert.IsType<ResultScene>(_scenes.Current);
    }

    [Fact]
    public void ObstacleBornOutside_LivesUntilItCrosses()
    {
        // 맨 윗줄(플레이어와 다른 줄)을 왼쪽 바깥에서 오른쪽으로 가로지르는 막대
        GameObject bar = _play.AddObstacle(Shapes.Bar, -Shapes.Bar.Width, 0, 40f, 0f);
        _scenes.Update(0.05f);
        Assert.False(bar.IsDestroyed);            // 태어난 자리(판 바깥)에서 바로 지워지지 않는다
        for (int i = 0; i < 30; i++) _scenes.Update(0.05f);
        Assert.False(bar.IsDestroyed);            // 31프레임: 62칸 → 아직 판 오른쪽 끝 근처
        for (int i = 0; i < 10; i++) _scenes.Update(0.05f);
        Assert.True(bar.IsDestroyed);             // 오른쪽으로 완전히 나가면 지워진다
    }
}
