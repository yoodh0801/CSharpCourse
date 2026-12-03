// 여러 칸짜리 문자 모양. 공백(' ')은 빈칸이라 그리지도 않고 맞지도 않는다.
// 백슬래시는 한국어 콘솔 글꼴에서 ₩로 보이므로 쓰지 않는다
class Shape
{
    private readonly string[] _rows;

    public Shape(string[] rows)
    {
        _rows = rows;
        Height = rows.Length;
        int width = 0;
        foreach (string row in rows)
            if (row.Length > width) width = row.Length;
        Width = width;                     // 가장 긴 줄 = 바깥 사각형의 너비
    }

    public int Width { get; }
    public int Height { get; }

    /// <summary>(x, y) 칸이 채워져 있는가. 모양 밖이거나 공백이면 false.</summary>
    public bool IsFilled(int x, int y)
    {
        if (y < 0 || y >= Height) return false;
        string row = _rows[y];
        if (x < 0 || x >= row.Length) return false;
        return row[x] != ' ';
    }

    /// <summary>(x, y) 칸의 글자. IsFilled가 true인 칸에만 쓴다.</summary>
    public char GetChar(int x, int y)
    {
        return _rows[y][x];
    }

    /// <summary>두 모양을 각자의 왼쪽 위 칸에 놓았을 때, 채워진 칸이 하나라도 겹치면 true.</summary>
    public static bool CellsOverlap(Shape a, int ax, int ay, Shape b, int bx, int by)
    {
        for (int y = 0; y < a.Height; y++)
            for (int x = 0; x < a.Width; x++)
                if (a.IsFilled(x, y) && b.IsFilled(ax + x - bx, ay + y - by)) return true;
        return false;
    }
}
