using System;
using System.Collections.Generic;

namespace MazeCrawlerNet9;

public enum TileType
{
    VoidWall,
    Floor,
    Corridor,
    Door,
    Monster,
    Trap,
    Heal,
    Treasure,
    Boss
}

public enum RoomKind
{
    Start,
    Normal,
    Monster,
    Trap,
    Heal,
    Treasure,
    Boss
}

public readonly record struct Point(int X, int Y);

public sealed class Room
{
    public int Id { get; init; }
    public int X { get; init; }
    public int Y { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
    public RoomKind Kind { get; init; }
    public Point Center => new(X + Width / 2, Y + Height / 2);
    public List<Point> Entrances { get; } = new();

    public bool IntersectsWithGap(Room other, int minGap)
    {
        return X - minGap < other.X + other.Width &&
               X + Width + minGap > other.X &&
               Y - minGap < other.Y + other.Height &&
               Y + Height + minGap > other.Y;
    }

    public bool Contains(int px, int py)
    {
        return px >= X && px < X + Width && py >= Y && py < Y + Height;
    }
}

public sealed class WorldMap
{
    public const int MapSize = 300;
    public const int MinRoomGap = 6;
    public const int MinRoomCount = 15;
    public const int MaxGenerationAttempts = 20;

    public TileType[,] Tiles { get; } = new TileType[MapSize, MapSize];
    public bool[,] Discovered { get; } = new bool[MapSize, MapSize];
    public List<Room> Rooms { get; } = new();
    public Room StartRoom { get; private set; } = null!;
    public Room BossRoom { get; private set; } = null!;
    public Point PlayerSpawn { get; private set; }

    private readonly Random _rng = new();

    public bool TryGenerate(out int attemptsUsed)
    {
        for (int attempt = 1; attempt <= MaxGenerationAttempts; attempt++)
        {
            attemptsUsed = attempt;
            if (GenerateSingleAttempt())
            {
                return true;
            }
        }

        attemptsUsed = MaxGenerationAttempts;
        return false;
    }

    private bool GenerateSingleAttempt()
    {
        TileType[] temps = Tiles.Cast<TileType>().ToArray();
        Array.Fill(temps, TileType.VoidWall);
        for (int x = 0; x < MapSize; x++)
        {
            for (int y = 0; y < MapSize; y++)
            {
                Tiles[x, y] = TileType.VoidWall;
                Discovered[x, y] = false;
            }
        }
        Rooms.Clear();

        // 1. 보스 방 배치 (15x15 고정)
        Room? boss = TryPlaceRoom(0, 15, 15, RoomKind.Boss, maxTries: 500);
        if (boss == null) return false;
        Rooms.Add(boss);
        BossRoom = boss;

        // 2. 시작 방 배치 (5x5 ~ 7x7)
        int startW = _rng.Next(5, 8);
        int startH = _rng.Next(5, 8);
        Room? start = TryPlaceRoom(1, startW, startH, RoomKind.Start, maxTries: 500);
        if (start == null) return false;
        Rooms.Add(start);
        StartRoom = start;

        // 3. 일반 및 이벤트 방 배치 (3x3 ~ 7x7, 최소 15개 이상 확보 목표 -> 총 24~32개 시도)
        int targetRoomCount = _rng.Next(24, 33);
        int nextId = 2;
        int placementBudget = 5000;

        while (Rooms.Count < targetRoomCount && placementBudget-- > 0)
        {
            int w = _rng.Next(3, 8);
            int h = _rng.Next(3, 8);
            RoomKind kind = RollRoomKind();
            Room? candidate = TryPlaceRoom(nextId, w, h, kind, maxTries: 1);
            if (candidate != null)
            {
                Rooms.Add(candidate);
                nextId++;
            }
        }

        // 조건 검사: 최대/생성 방 개수가 15개 미만이면 실패 처리 후 재시도
        if (Rooms.Count < MinRoomCount)
        {
            return false;
        }

        // 4. 모든 방 바닥 타일 조각
        foreach (Room room in Rooms)
        {
            CarveRoom(room);
        }

        // 5. MST(최소 신장 트리) + 추가 루프로 통로 연결 및 입구(Door) 생성
        ConnectAllRooms();

        // 6. 방 내부 이벤트 오브젝트 배치
        PopulateRoomFeatures();

        // 7. 검증: 시작 방 출구에서 보스 방 입구까지 실제 이동 가능한 경로가 존재하는지 BFS 확인
        PlayerSpawn = StartRoom.Center;
        Tiles[PlayerSpawn.X, PlayerSpawn.Y] = TileType.Floor;

        if (!VerifyPathFromStartExitToBossEntrance())
        {
            return false;
        }

        return true;
    }

    private Room? TryPlaceRoom(int id, int width, int height, RoomKind kind, int maxTries)
    {
        const int borderPadding = 4;
        for (int i = 0; i < maxTries; i++)
        {
            int x = _rng.Next(borderPadding, MapSize - width - borderPadding);
            int y = _rng.Next(borderPadding, MapSize - height - borderPadding);
            Room candidate = new Room
            {
                Id = id,
                X = x,
                Y = y,
                Width = width,
                Height = height,
                Kind = kind
            };

            bool overlap = false;
            foreach (Room existing in Rooms)
            {
                if (candidate.IntersectsWithGap(existing, MinRoomGap))
                {
                    overlap = true;
                    break;
                }
            }

            if (!overlap)
            {
                return candidate;
            }
        }
        return null;
    }

    private RoomKind RollRoomKind()
    {
        int roll = _rng.Next(100);
        return roll switch
        {
            < 35 => RoomKind.Monster,
            < 55 => RoomKind.Trap,
            < 75 => RoomKind.Heal,
            < 92 => RoomKind.Treasure,
            _ => RoomKind.Normal
        };
    }

    private void CarveRoom(Room room)
    {
        for (int x = room.X; x < room.X + room.Width; x++)
        {
            for (int y = room.Y; y < room.Y + room.Height; y++)
            {
                Tiles[x, y] = TileType.Floor;
            }
        }
    }

    private void ConnectAllRooms()
    {
        int n = Rooms.Count;
        bool[] inTree = new bool[n];
        int[] minDist = new int[n];
        int[] parent = new int[n];

        Array.Fill(minDist, int.MaxValue);
        Array.Fill(parent, -1);
        minDist[0] = 0;

        for (int step = 0; step < n; step++)
        {
            int u = -1;
            for (int i = 0; i < n; i++)
            {
                if (!inTree[i] && (u == -1 || minDist[i] < minDist[u]))
                {
                    u = i;
                }
            }

            if (u == -1) break;
            inTree[u] = true;

            if (parent[u] != -1)
            {
                CarveCorridorBetween(Rooms[parent[u]], Rooms[u]);
            }

            for (int v = 0; v < n; v++)
            {
                if (inTree[v]) continue;
                int dist = Manhattan(Rooms[u].Center, Rooms[v].Center);
                if (dist < minDist[v])
                {
                    minDist[v] = dist;
                    parent[v] = u;
                }
            }
        }

        // 탐험의 재미를 위해 가까운 방 사이 2개의 추가 연결 통로 생성
        for (int extra = 0; extra < 2 && n > 4; extra++)
        {
            int a = _rng.Next(n);
            int b = _rng.Next(n);
            if (a != b)
            {
                CarveCorridorBetween(Rooms[a], Rooms[b]);
            }
        }
    }

    private void CarveCorridorBetween(Room from, Room to)
    {
        Point a = from.Center;
        Point b = to.Center;

        int cx = a.X;
        int cy = a.Y;

        bool horizontalFirst = _rng.Next(2) == 0;
        if (horizontalFirst)
        {
            while (cx != b.X)
            {
                cx += Math.Sign(b.X - cx);
                ApplyCorridorStep(cx, cy, from, to);
            }
            while (cy != b.Y)
            {
                cy += Math.Sign(b.Y - cy);
                ApplyCorridorStep(cx, cy, from, to);
            }
        }
        else
        {
            while (cy != b.Y)
            {
                cy += Math.Sign(b.Y - cy);
                ApplyCorridorStep(cx, cy, from, to);
            }
            while (cx != b.X)
            {
                cx += Math.Sign(b.X - cx);
                ApplyCorridorStep(cx, cy, from, to);
            }
        }
    }

    private void ApplyCorridorStep(int x, int y, Room from, Room to)
    {
        if (from.Contains(x, y) || to.Contains(x, y))
        {
            return;
        }

        // 다른 방 내부에 닿는 경우에도 바닥 보존
        foreach (Room r in Rooms)
        {
            if (r.Contains(x, y))
            {
                return;
            }
        }

        // 방 외곽 바로 바깥 1칸(출입구 위치)인지 확인
        bool adjacentToFrom = IsAdjacentToRoom(x, y, from);
        bool adjacentToTo = IsAdjacentToRoom(x, y, to);

        if (adjacentToFrom || adjacentToTo)
        {
            if (Tiles[x, y] == TileType.VoidWall)
            {
                Tiles[x, y] = TileType.Door;
                Point doorPt = new(x, y);
                if (adjacentToFrom && !from.Entrances.Contains(doorPt)) from.Entrances.Add(doorPt);
                if (adjacentToTo && !to.Entrances.Contains(doorPt)) to.Entrances.Add(doorPt);
            }
        }
        else if (Tiles[x, y] == TileType.VoidWall)
        {
            Tiles[x, y] = TileType.Corridor;
        }
    }

    private static bool IsAdjacentToRoom(int x, int y, Room room)
    {
        if (room.Contains(x, y)) return false;
        bool withinX = x >= room.X && x < room.X + room.Width;
        bool withinY = y >= room.Y && y < room.Y + room.Height;

        if (withinX && (y == room.Y - 1 || y == room.Y + room.Height)) return true;
        if (withinY && (x == room.X - 1 || x == room.X + room.Width)) return true;
        return false;
    }

    private void PopulateRoomFeatures()
    {
        foreach (Room room in Rooms)
        {
            if (room.Kind == RoomKind.Start || room.Kind == RoomKind.Normal) continue;

            if (room.Kind == RoomKind.Boss)
            {
                Point c = room.Center;
                Tiles[c.X, c.Y] = TileType.Boss;
                // 보스 방 호위 몬스터 및 보급 배치
                Tiles[room.X + 2, room.Y + 2] = TileType.Monster;
                Tiles[room.X + room.Width - 3, room.Y + 2] = TileType.Monster;
                Tiles[room.X + 2, room.Y + room.Height - 3] = TileType.Heal;
                Tiles[room.X + room.Width - 3, room.Y + room.Height - 3] = TileType.Treasure;
                continue;
            }

            int count = room.Width >= 6 || room.Height >= 6 ? 2 : 1;
            for (int i = 0; i < count; i++)
            {
                int fx = _rng.Next(room.X, room.X + room.Width);
                int fy = _rng.Next(room.Y, room.Y + room.Height);
                if (Tiles[fx, fy] != TileType.Floor) continue;

                Tiles[fx, fy] = room.Kind switch
                {
                    RoomKind.Monster => TileType.Monster,
                    RoomKind.Trap => TileType.Trap,
                    RoomKind.Heal => TileType.Heal,
                    RoomKind.Treasure => TileType.Treasure,
                    _ => TileType.Floor
                };
            }
        }
    }

    private bool VerifyPathFromStartExitToBossEntrance()
    {
        if (StartRoom.Entrances.Count == 0 || BossRoom.Entrances.Count == 0)
        {
            return false;
        }

        HashSet<Point> bossEntrances = new(BossRoom.Entrances);
        bool[,] visited = new bool[MapSize, MapSize];
        Queue<Point> queue = new();

        foreach (Point startExit in StartRoom.Entrances)
        {
            if (IsWalkable(startExit.X, startExit.Y))
            {
                visited[startExit.X, startExit.Y] = true;
                queue.Enqueue(startExit);
            }
        }

        int[] dx = { 1, -1, 0, 0 };
        int[] dy = { 0, 0, 1, -1 };

        while (queue.Count > 0)
        {
            Point curr = queue.Dequeue();
            if (bossEntrances.Contains(curr))
            {
                return true;
            }

            for (int dir = 0; dir < 4; dir++)
            {
                int nx = curr.X + dx[dir];
                int ny = curr.Y + dy[dir];
                if (nx < 0 || nx >= MapSize || ny < 0 || ny >= MapSize) continue;
                if (visited[nx, ny] || !IsWalkable(nx, ny)) continue;

                visited[nx, ny] = true;
                queue.Enqueue(new Point(nx, ny));
            }
        }

        return false;
    }

    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || x >= MapSize || y < 0 || y >= MapSize) return false;
        return Tiles[x, y] != TileType.VoidWall;
    }

    public void RevealAround(int cx, int cy, int radius)
    {
        for (int x = cx - radius; x <= cx + radius; x++)
        {
            for (int y = cy - radius; y <= cy + radius; y++)
            {
                if (x >= 0 && x < MapSize && y >= 0 && y < MapSize)
                {
                    Discovered[x, y] = true;
                }
            }
        }
    }

    private static int Manhattan(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
}
