using ConsoleEngine;

// 모양 피하기: 엔진 v0.7.0을 고치지 않고, 게임 쪽 클래스만 더해서 만든다 (.NET 9)
var game = new SceneGame(Arena.Width, Arena.Height, new TitleScene());
game.ShowStats = true;
game.Run();
