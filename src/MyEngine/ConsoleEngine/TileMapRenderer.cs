using ConsoleEngine;

/// <summary>지도에서 화면에 보이는 칸만 그린다. 지도의 왼쪽 위 = 오브젝트 위치. (v0.11.0)</summary>
public class TileMapRenderer : Component
{
    public TileMapRenderer(TileMap map, int layer = 0)
    {
        Map = map;
        Layer = layer;
    }

    public TileMap Map { get; }
    public int Layer { get; set; }

    /// <summary>타일 글자별 색. 없는 글자는 기본색.</summary>
    public Dictionary<char, ConsoleColor> Colors { get; } = new Dictionary<char, ConsoleColor>();
   
    public override void Render(Screen screen)
    {
        int ox = (int)MathF.Floor(Owner.X);
        int oy = (int)MathF.Floor(Owner.Y);
        int left = Math.Max(0, screen.ViewX - ox);                       // 보이는 범위만
        int right = Math.Min(Map.Width, screen.ViewX - ox + screen.Width);
        int top = Math.Max(0, screen.ViewY - oy);
        int bottom = Math.Min(Map.Height, screen.ViewY - oy + screen.Height);
        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                char tile = Map.GetTile(x, y);
                if (tile == ' ') continue;
                ConsoleColor color = Colors.TryGetValue(tile, out ConsoleColor c) ? c : Screen.DefaultColor;
                screen.DrawWorld(ox + x, oy + y, tile, color, Layer);
            }
        }
    }
}