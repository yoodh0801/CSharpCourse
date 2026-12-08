namespace ConsoleEngine;

/// <summary>글자로 그린 지도. 칸마다 타일 글자 하나. (v0.11.0)</summary>
public class TileMap
{
    private readonly char[,] _tiles;

    public TileMap(params string[] rows)
    {
        Height = rows.Length;
        int width = 0;
        foreach (string row in rows)
            if (row.Length > width) width = row.Length;
        Width = width;
        _tiles = new char[Height, Width];
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                _tiles[y, x] = x < rows[y].Length ? rows[y][x] : ' ';   // 짧은 줄은 빈칸
    }

    public int Width { get; }
    public int Height { get; }

    /// <summary>벽으로 치는 타일 글자들.</summary>
    public string SolidTiles { get; set; } = "#";

    /// <summary>(x, y)의 타일. 지도 밖은 벽('#')으로 본다 — 밖으로 걸어 나가지 못하게.</summary>
    public char GetTile(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return '#';
        return _tiles[y, x];
    }

    public void SetTile(int x, int y, char tile)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        _tiles[y, x] = tile;
    }

    public bool IsSolid(int x, int y)
    {
        return SolidTiles.Contains(GetTile(x, y));
    }
    /// <summary>상자가 덮는 칸 중에 벽이 하나라도 있으면 true.</summary>
    public bool Overlaps(Box box)
    {
        int left = (int)MathF.Floor(box.X);
        int right = (int)MathF.Ceiling(box.Right) - 1;     // 반열린 구간의 마지막 칸
        int top = (int)MathF.Floor(box.Y);
        int bottom = (int)MathF.Ceiling(box.Bottom) - 1;
        for (int y = top; y <= bottom; y++)
            for (int x = left; x <= right; x++)
                if (IsSolid(x, y)) return true;
        return false;
    }

    /// <summary>타일 글자 하나의 첫 위치 (출발점 'S' 같은 표시). 없으면 (-1, -1).</summary>
    public (int X, int Y) Find(char tile)
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (_tiles[y, x] == tile) return (x, y);
        return (-1, -1);
    }
}