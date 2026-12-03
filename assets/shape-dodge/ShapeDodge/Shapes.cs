// 이 게임에서 쓰는 모양들. 충돌 상자는 모양의 바깥 사각형(Width × Height)이다
static class Shapes
{
    // 플레이어 3×2. 아래 가운데는 빈칸 — 그 칸으로는 장애물이 지나가도 맞지 않는다
    public static readonly Shape Player = new Shape(new string[] { "<@>", "^ ^" });

    public static readonly Shape Small = new Shape(new string[] { "##" });
    public static readonly Shape Block = new Shape(new string[] { "####", "####" });
    public static readonly Shape Bar = new Shape(new string[] { "========" });
    public static readonly Shape Pole = new Shape(new string[] { "|", "|", "|", "|" });
    public static readonly Shape LBlock = new Shape(new string[] { "#  ", "#  ", "###" });  // 바깥 3×3, 채운 칸 5개
    public static readonly Shape Cross = new Shape(new string[] { " + ", "+++", " + " });   // 바깥 3×3, 채운 칸 5개

    public static readonly Shape[] Obstacles = { Small, Block, Bar, Pole, LBlock, Cross };
}
