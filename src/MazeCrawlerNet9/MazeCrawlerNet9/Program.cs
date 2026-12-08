using System;
using System.Text;

namespace MazeCrawlerNet9;

internal static class Program
{
    // 2:1 가로 비율(한 타일당 2문자) 뷰포트 크기: 35x23 타일 -> 콘솔 가로 70칸 사용
    private const int ViewportTilesW = 35;
    private const int ViewportTilesH = 23;
    private const int ScreenWidth = 96;
    private const int ScreenHeight = 27;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        WorldMap world = new();
        if (!world.TryGenerate(out int attempts))
        {
            Console.WriteLine($"[생성 취소] 최대 재시도 횟수({WorldMap.MaxGenerationAttempts}회) 내에 조건을 만족하는 미로를 생성하지 못해 작업을 취소했습니다.");
            return;
        }

        int playerX = world.PlayerSpawn.X;
        int playerY = world.PlayerSpawn.Y;
        int hp = 100;
        int maxHp = 100;
        int atk = 15;
        int gold = 0;
        int kills = 0;
        bool bossDefeated = false;
        string statusMessage = $"맵 생성 성공 ({attempts}회 시도, 총 방 {world.Rooms.Count}개). WASD/방향키로 이동!";

        world.RevealAround(playerX, playerY, 5);

        using ConsoleDoubleBuffer buffer = new(ScreenWidth, ScreenHeight);

        while (true)
        {
            RenderFrame(buffer, world, playerX, playerY, hp, maxHp, atk, gold, kills, bossDefeated, statusMessage);

            if (hp <= 0)
            {
                Console.ReadKey(true);
                break;
            }

            if (bossDefeated)
            {
                Console.ReadKey(true);
                break;
            }

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            int dx = 0;
            int dy = 0;

            switch (keyInfo.Key)
            {
                case ConsoleKey.W:
                case ConsoleKey.UpArrow:
                    dy = -1;
                    break;
                case ConsoleKey.S:
                case ConsoleKey.DownArrow:
                    dy = 1;
                    break;
                case ConsoleKey.A:
                case ConsoleKey.LeftArrow:
                    dx = -1;
                    break;
                case ConsoleKey.D:
                case ConsoleKey.RightArrow:
                    dx = 1;
                    break;
                case ConsoleKey.R:
                    if (!world.TryGenerate(out attempts))
                    {
                        statusMessage = $"재생성 실패 ({WorldMap.MaxGenerationAttempts}회 초과) - 현재 맵 유지";
                    }
                    else
                    {
                        playerX = world.PlayerSpawn.X;
                        playerY = world.PlayerSpawn.Y;
                        hp = maxHp;
                        atk = 15;
                        gold = 0;
                        kills = 0;
                        bossDefeated = false;
                        world.RevealAround(playerX, playerY, 5);
                        statusMessage = $"새 맵 생성 완료 ({attempts}회 시도, 방 {world.Rooms.Count}개)!";
                    }
                    continue;
                case ConsoleKey.Q:
                case ConsoleKey.Escape:
                    return;
                default:
                    continue;
            }

            int nextX = playerX + dx;
            int nextY = playerY + dy;

            if (!world.IsWalkable(nextX, nextY))
            {
                statusMessage = "벽(##)으로 막혀 있습니다.";
                continue;
            }

            playerX = nextX;
            playerY = nextY;
            world.RevealAround(playerX, playerY, 5);

            TileType currentTile = world.Tiles[playerX, playerY];
            switch (currentTile)
            {
                case TileType.Monster:
                    int dmg = Math.Max(4, 22 - atk / 2);
                    hp = Math.Max(0, hp - dmg);
                    kills++;
                    gold += 25;
                    world.Tiles[playerX, playerY] = TileType.Floor;
                    statusMessage = hp > 0
                        ? $"몬스터(MM) 처치! 피해 -{dmg}, 골드 +25 획득."
                        : "몬스터와 전투 중 쓰러졌습니다... [아무 키나 눌러 종료]";
                    break;

                case TileType.Trap:
                    hp = Math.Max(0, hp - 15);
                    world.Tiles[playerX, playerY] = TileType.Floor;
                    statusMessage = hp > 0
                        ? "함정(^^) 발동! 체력 -15 감소."
                        : "함정에 걸려 쓰러졌습니다... [아무 키나 눌러 종료]";
                    break;

                case TileType.Heal:
                    int healed = Math.Min(maxHp - hp, 30);
                    hp += healed;
                    world.Tiles[playerX, playerY] = TileType.Floor;
                    statusMessage = $"회복 샘(++) 발견! 체력 +{healed} 회복.";
                    break;

                case TileType.Treasure:
                    atk += 5;
                    gold += 100;
                    world.Tiles[playerX, playerY] = TileType.Floor;
                    statusMessage = "보물 상자($$) 개봉! 공격력 +5, 골드 +100 획득!";
                    break;

                case TileType.Boss:
                    int bossDmg = Math.Max(10, 45 - atk);
                    hp = Math.Max(0, hp - bossDmg);
                    if (hp > 0)
                    {
                        bossDefeated = true;
                        world.Tiles[playerX, playerY] = TileType.Floor;
                        statusMessage = "보스(BB) 격파 성공! 던전을 클리어했습니다! [아무 키나 눌러 종료]";
                    }
                    else
                    {
                        statusMessage = "보스(BB)에게 패배했습니다... [아무 키나 눌러 종료]";
                    }
                    break;

                case TileType.Door:
                    statusMessage = "방 입구([])를 통과했습니다.";
                    break;

                default:
                    statusMessage = $"이동 중... 좌표 ({playerX}, {playerY})";
                    break;
            }
        }
    }

    private static void RenderFrame(
        ConsoleDoubleBuffer buffer,
        WorldMap world,
        int playerX,
        int playerY,
        int hp,
        int maxHp,
        int atk,
        int gold,
        int kills,
        bool bossDefeated,
        string statusMessage)
    {
        buffer.Clear();

        // 플레이어 중심 카메라 오프셋 계산 (300x300 월드 경계 클램핑)
        int camX = Math.Clamp(playerX - ViewportTilesW / 2, 0, WorldMap.MapSize - ViewportTilesW);
        int camY = Math.Clamp(playerY - ViewportTilesH / 2, 0, WorldMap.MapSize - ViewportTilesH);

        for (int vy = 0; vy < ViewportTilesH; vy++)
        {
            for (int vx = 0; vx < ViewportTilesW; vx++)
            {
                int wx = camX + vx;
                int wy = camY + vy;

                if (wx == playerX && wy == playerY)
                {
                    // 이스케이프 문자 없이 순수 '' 2글자로 플레이어 표현 (2:1 비율 보정)
                    buffer.WriteTile(vx, vy, "''", ConsoleColor.Cyan, ConsoleColor.DarkBlue);
                    continue;
                }

                TileType tile = world.Tiles[wx, wy];
                var (glyph, fg, bg) = GetTileVisual(tile);
                buffer.WriteTile(vx, vy, glyph, fg, bg);
            }
        }

        // 우측 HUD 패널 (x = 72부터)
        int hudX = ViewportTilesW * 2 + 2;
        buffer.WriteText(hudX, 0, "=== MAZE CRAWLER ===", ConsoleColor.Yellow);
        buffer.WriteText(hudX, 2, $"HP  : {hp}/{maxHp}", hp <= 30 ? ConsoleColor.Red : ConsoleColor.Green);
        buffer.WriteText(hudX, 3, $"ATK : {atk}", ConsoleColor.White);
        buffer.WriteText(hudX, 4, $"GOLD: {gold}", ConsoleColor.Yellow);
        buffer.WriteText(hudX, 5, $"KILL: {kills}", ConsoleColor.Gray);
        buffer.WriteText(hudX, 7, $"POS : ({playerX},{playerY})", ConsoleColor.Cyan);
        buffer.WriteText(hudX, 8, $"BOSS: ({world.BossRoom.Center.X},{world.BossRoom.Center.Y})", ConsoleColor.Magenta);
        buffer.WriteText(hudX, 9, $"ROOM: {world.Rooms.Count}개", ConsoleColor.Gray);

        buffer.WriteText(hudX, 11, "--- TILE LEGEND ---", ConsoleColor.DarkGray);
        buffer.WriteText(hudX, 12, "'' : 플레이어", ConsoleColor.Cyan);
        buffer.WriteText(hudX, 13, "## : 벽", ConsoleColor.DarkGray);
        buffer.WriteText(hudX, 14, ".. : 방 바닥", ConsoleColor.Gray);
        buffer.WriteText(hudX, 15, ":: : 연결 통로", ConsoleColor.DarkYellow);
        buffer.WriteText(hudX, 16, "[] : 방 입구/출구", ConsoleColor.White);
        buffer.WriteText(hudX, 17, "MM : 몬스터 전투", ConsoleColor.Red);
        buffer.WriteText(hudX, 18, "^^ : 함정", ConsoleColor.DarkRed);
        buffer.WriteText(hudX, 19, "++ : 체력 회복", ConsoleColor.Green);
        buffer.WriteText(hudX, 20, "$$ : 보물 상자", ConsoleColor.Yellow);
        buffer.WriteText(hudX, 21, "BB : 보스 (15x15)", ConsoleColor.Magenta);

        buffer.WriteText(hudX, 23, "[WASD/방향키] 이동", ConsoleColor.DarkCyan);
        buffer.WriteText(hudX, 24, "[R] 맵 재생성 [Q] 종료", ConsoleColor.DarkCyan);

        // 하단 상태 메시지 바
        buffer.WriteText(0, ViewportTilesH + 1, new string('-', ScreenWidth), ConsoleColor.DarkGray);
        ConsoleColor msgColor = bossDefeated ? ConsoleColor.Green : (hp <= 0 ? ConsoleColor.Red : ConsoleColor.White);
        buffer.WriteText(0, ViewportTilesH + 2, $"상태: {statusMessage}", msgColor);

        buffer.Present();
    }

    private static (string glyph, ConsoleColor fg, ConsoleColor bg) GetTileVisual(TileType tile)
    {
        return tile switch
        {
            TileType.VoidWall => ("##", ConsoleColor.DarkGray, ConsoleColor.Black),
            TileType.Floor => ("..", ConsoleColor.Gray, ConsoleColor.Black),
            TileType.Corridor => ("::", ConsoleColor.DarkYellow, ConsoleColor.Black),
            TileType.Door => ("[]", ConsoleColor.White, ConsoleColor.DarkGray),
            TileType.Monster => ("MM", ConsoleColor.Red, ConsoleColor.Black),
            TileType.Trap => ("^^", ConsoleColor.DarkRed, ConsoleColor.Black),
            TileType.Heal => ("++", ConsoleColor.Green, ConsoleColor.Black),
            TileType.Treasure => ("$$", ConsoleColor.Yellow, ConsoleColor.Black),
            TileType.Boss => ("BB", ConsoleColor.Magenta, ConsoleColor.DarkMagenta),
            _ => ("  ", ConsoleColor.Gray, ConsoleColor.Black)
        };
    }
}
