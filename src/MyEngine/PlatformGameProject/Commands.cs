using ConsoleEngine;

public class MoveCommand : ICommand
{
    private readonly PlatformerGame _game;
    private readonly int _dir;

    public MoveCommand(PlatformerGame game, int dir)
    {
        _game = game;
        _dir = dir;
    }

    public void Execute()
    {
        _game.SetMoveInput(_dir);
    }
}

public class JumpCommand : ICommand
{
    private readonly PlatformerGame _game;

    public JumpCommand(PlatformerGame game)
    {
        _game = game;
    }

    public void Execute()
    {
        _game.Jump();
    }
}
