using ConsoleEngine;

// 타이틀: Enter로 시작, Esc로 종료
class TitleScene : Scene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Enter) ChangeTo(new PlayScene());
        if (key == ConsoleKey.Escape) QuitGame();
    }

    public override void Render(Screen screen)
    {
        screen.DrawText(19, 7, "S H A P E   D O D G E");
        screen.DrawText(14, 10, "Arrows : move anywhere on screen");
        screen.DrawText(14, 11, "Shapes come from all four sides");
        screen.DrawText(14, 12, "Survive 60 seconds");
        screen.DrawText(14, 15, "ENTER: start   ESC: quit");
        screen.DrawText(0, Arena.Height - 1, "engine v" + EngineInfo.Version);
    }
}

// 결과: 성공·실패와 버틴 시간. R은 다시, Enter·Esc는 타이틀로
class ResultScene : Scene
{
    private readonly bool _cleared;
    private readonly float _time;

    public ResultScene(bool cleared, float time)
    {
        _cleared = cleared;
        _time = time;
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.R) ChangeTo(new PlayScene());
        if (key == ConsoleKey.Enter || key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Render(Screen screen)
    {
        screen.DrawText(25, 9, _cleared ? "CLEAR!" : "GAME OVER");
        screen.DrawText(25, 11, $"TIME {_time:0.0}s");
        screen.DrawText(19, 14, "R: retry   ENTER: title");
    }
}
