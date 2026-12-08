using System;
using System.Collections.Generic;
using System.Text;

namespace MazeGame
{
    class Program
    {
        // 미로 전체 크기 (반드시 홀수여야 알고리즘이 정상 작동함)
        const int MapWidth = 51;
        const int MapHeight = 51;

        // 카메라 뷰포트 크기 (홀수 권장, 플레이어가 정중앙에 위치)
        const int ViewWidth = 25;
        const int ViewHeight = 15;

        // 타일 종류
        const int TILE_WALL = 0;
        const int TILE_PATH = 1;
        const int TILE_EXIT = 2;

        static int[,] map = new int[MapHeight, MapWidth];
        static int playerX = 1;
        static int playerY = 1;
        static int moveCount = 0;

        // 더블 버퍼링을 위한 2차원 문자열 버퍼 (가로 2:1 비율 보정을 위해 2글자 단위 저장)
        static string[,] frontBuffer = new string[ViewHeight + 4, ViewWidth];
        static string[,] backBuffer = new string[ViewHeight + 4, ViewWidth];

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
            Console.Title = "C# .NET 9.0 카메라 타일맵 미로 찾기";

            InitBuffers();
            GenerateMaze(1, 1);
            PlaceExit();

            bool isPlaying = true;
            while (isPlaying)
            {
                RenderToBackBuffer();
                SwapBuffersAndDraw();

                if (map[playerY, playerX] == TILE_EXIT)
                {
                    ShowClearMessage();
                    break;
                }

                isPlaying = HandleInput();
            }

            Console.CursorVisible = true;
            Console.ResetColor();
            Console.SetCursorPosition(0, ViewHeight + 5);
        }

        // 버퍼 초기화
        static void InitBuffers()
        {
            for (int y = 0; y < ViewHeight + 4; y++)
            {
                for (int x = 0; x < ViewWidth; x++)
                {
                    frontBuffer[y, x] = "";
                    backBuffer[y, x] = "  ";
                }
            }
        }

        // 재귀적 백트래킹(DFS) 미로 생성 알고리즘
        static void GenerateMaze(int startX, int startY)
        {
            // 전체를 벽으로 초기화
            for (int y = 0; y < MapHeight; y++)
                for (int x = 0; x < MapWidth; x++)
                    map[y, x] = TILE_WALL;

            Random rand = new Random();
            Stack<(int x, int y)> stack = new Stack<(int x, int y)>();
            map[startY, startX] = TILE_PATH;
            stack.Push((startX, startY));

            // 상, 하, 좌, 우 (2칸씩 이동)
            int[] dx = { 0, 0, -2, 2 };
            int[] dy = { -2, 2, 0, 0 };

            while (stack.Count > 0)
            {
                var current = stack.Peek();
                List<int> validDirs = new List<int>();

                for (int i = 0; i < 4; i++)
                {
                    int nx = current.x + dx[i];
                    int ny = current.y + dy[i];

                    if (nx > 0 && nx < MapWidth - 1 && ny > 0 && ny < MapHeight - 1)
                    {
                        if (map[ny, nx] == TILE_WALL)
                        {
                            validDirs.Add(i);
                        }
                    }
                }

                if (validDirs.Count > 0)
                {
                    int dir = validDirs[rand.Next(validDirs.Count)];
                    int nx = current.x + dx[dir];
                    int ny = current.y + dy[dir];

                    // 중간 벽 허물기
                    map[current.y + dy[dir] / 2, current.x + dx[dir] / 2] = TILE_PATH;
                    map[ny, nx] = TILE_PATH;

                    stack.Push((nx, ny));
                }
                else
                {
                    stack.Pop();
                }
            }
        }

        // 우측 하단 가장 먼 통로에 출구 배치
        static void PlaceExit()
        {
            for (int y = MapHeight - 2; y >= 1; y--)
            {
                for (int x = MapWidth - 2; x >= 1; x--)
                {
                    if (map[y, x] == TILE_PATH)
                    {
                        map[y, x] = TILE_EXIT;
                        return;
                    }
                }
            }
        }

        // 카메라 영역 계산 후 백버퍼에 그리기
        static void RenderToBackBuffer()
        {
            int halfW = ViewWidth / 2;
            int halfH = ViewHeight / 2;

            // 카메라 좌상단 월드 좌표 계산 (맵 경계 클램핑 적용)
            int camX = Math.Clamp(playerX - halfW, 0, MapWidth - ViewWidth);
            int camY = Math.Clamp(playerY - halfH, 0, MapHeight - ViewHeight);

            for (int vy = 0; vy < ViewHeight; vy++)
            {
                for (int vx = 0; vx < ViewWidth; vx++)
                {
                    int worldX = camX + vx;
                    int worldY = camY + vy;

                    // 가로세로 2:1 비율 해결을 위해 모든 타일을 정확히 2칸(2 bytes/columns) 문자열로 표현
                    if (worldX == playerX && worldY == playerY)
                    {
                        backBuffer[vy, vx] = "● "; // 플레이어
                    }
                    else
                    {
                        switch (map[worldY, worldX])
                        {
                            case TILE_WALL:
                                backBuffer[vy, vx] = "██"; // 벽 (2칸 꽉 찬 블록)
                                break;
                            case TILE_PATH:
                                backBuffer[vy, vx] = "  "; // 길 (공백 2칸)
                                break;
                            case TILE_EXIT:
                                // 이스케이프 문자('\\') 사용 예시 및 출구 표시
                                backBuffer[vy, vx] = "\\/"; // 이스케이프 처리된 역슬래시+슬래시 출구 기호
                                break;
                        }
                    }
                }
            }

            // 하단 UI 정보 구성 (2글자 단위 정렬)
            ClearUIRows();
            WriteStringToBuffer(ViewHeight + 1, $"[조작] WASD / 방향키: 이동 | R: 새 미로 | Q: 종료");
            WriteStringToBuffer(ViewHeight + 2, $"[정보] 위치: ({playerX:D2}, {playerY:D2}) | 이동 횟수: {moveCount} | 탈출구: \\/");
        }

        static void ClearUIRows()
        {
            for (int y = ViewHeight; y < ViewHeight + 4; y++)
                for (int x = 0; x < ViewWidth; x++)
                    backBuffer[y, x] = "  ";
        }

        static void WriteStringToBuffer(int row, string text)
        {
            // 한글(2칸)과 영문(1칸) 폭을 계산하여 2칸 단위 셀에 배치
            int col = 0;
            string temp = "";
            int widthAcc = 0;

            foreach (char c in text)
            {
                int charWidth = (c >= 0xAC00 && c <= 0xD7A3) ? 2 : 1;
                temp += c;
                widthAcc += charWidth;

                if (widthAcc >= 2)
                {
                    if (col < ViewWidth)
                    {
                        backBuffer[row, col++] = temp;
                    }
                    temp = "";
                    widthAcc = 0;
                }
            }
            if (widthAcc == 1 && col < ViewWidth)
            {
                backBuffer[row, col] = temp + " ";
            }
        }

        // 더블 버퍼링 핵심: 이전 프레임(frontBuffer)과 다른 부분만 콘솔에 출력
        static void SwapBuffersAndDraw()
        {
            for (int y = 0; y < ViewHeight + 4; y++)
            {
                for (int x = 0; x < ViewWidth; x++)
                {
                    if (frontBuffer[y, x] != backBuffer[y, x])
                    {
                        // 가로 1타일 = 콘솔 커서 X좌표 2칸
                        Console.SetCursorPosition(x * 2, y);

                        string cell = backBuffer[y, x];
                        if (cell == "● ") Console.ForegroundColor = ConsoleColor.Cyan;
                        else if (cell == "\\/") Console.ForegroundColor = ConsoleColor.Yellow;
                        else if (cell == "██") Console.ForegroundColor = ConsoleColor.DarkGray;
                        else Console.ResetColor();

                        Console.Write(cell);
                        frontBuffer[y, x] = cell;
                    }
                }
            }
        }

        static bool HandleInput()
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            int nextX = playerX;
            int nextY = playerY;

            switch (keyInfo.Key)
            {
                case ConsoleKey.W:
                case ConsoleKey.UpArrow:
                    nextY--;
                    break;
                case ConsoleKey.S:
                case ConsoleKey.DownArrow:
                    nextY++;
                    break;
                case ConsoleKey.A:
                case ConsoleKey.LeftArrow:
                    nextX--;
                    break;
                case ConsoleKey.D:
                case ConsoleKey.RightArrow:
                    nextX++;
                    break;
                case ConsoleKey.R:
                    playerX = 1;
                    playerY = 1;
                    moveCount = 0;
                    GenerateMaze(1, 1);
                    PlaceExit();
                    return true;
                case ConsoleKey.Q:
                    return false;
            }

            if (nextX >= 0 && nextX < MapWidth && nextY >= 0 && nextY < MapHeight)
            {
                if (map[nextY, nextX] != TILE_WALL)
                {
                    playerX = nextX;
                    playerY = nextY;
                    moveCount++;
                }
            }

            return true;
        }

        static void ShowClearMessage()
        {
            Console.SetCursorPosition(0, ViewHeight + 3);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"축하합니다! 총 {moveCount}번 이동하여 미로를 탈출했습니다! (아무 키나 누르면 종료)");
            Console.ReadKey(true);
        }
    }
}
