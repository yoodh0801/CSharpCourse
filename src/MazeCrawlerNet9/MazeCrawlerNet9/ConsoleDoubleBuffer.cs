using System;
using System.Runtime.InteropServices;
using System.Text;

namespace MazeCrawlerNet9;

public sealed class ConsoleDoubleBuffer : IDisposable
{
    private readonly int _width;
    private readonly int _height;
    private readonly CharInfo[] _buffer;
    private readonly IntPtr _consoleHandle;
    private readonly bool _isWindows;
    private readonly StringBuilder _fallbackBuilder;

    public int Width => _width;
    public int Height => _height;

    [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
    private struct CharInfo
    {
        [FieldOffset(0)] public char UnicodeChar;
        [FieldOffset(2)] public short Attributes;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Coord
    {
        public short X;
        public short Y;
        public Coord(short x, short y) { X = x; Y = y; }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SmallRect
    {
        public short Left;
        public short Top;
        public short Right;
        public short Bottom;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool WriteConsoleOutputW(
        IntPtr hConsoleOutput,
        CharInfo[] lpBuffer,
        Coord dwBufferSize,
        Coord dwBufferCoord,
        ref SmallRect lpWriteRegion);

    private const int STD_OUTPUT_HANDLE = -11;

    public ConsoleDoubleBuffer(int width, int height)
    {
        _width = width;
        _height = height;
        _buffer = new CharInfo[width * height];
        _isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        _consoleHandle = _isWindows ? GetStdHandle(STD_OUTPUT_HANDLE) : IntPtr.Zero;
        _fallbackBuilder = new StringBuilder(width * height + height);

        Console.CursorVisible = false;
        if (_isWindows)
        {
            try
            {
                if (Console.WindowWidth < width) Console.WindowWidth = Math.Min(width, Console.LargestWindowWidth);
                if (Console.WindowHeight < height) Console.WindowHeight = Math.Min(height, Console.LargestWindowHeight);
                Console.SetBufferSize(Math.Max(Console.BufferWidth, width), Math.Max(Console.BufferHeight, height));
            }
            catch
            {
                // Ignore terminal resize restrictions
            }
        }
    }

    public void Clear(ConsoleColor fg = ConsoleColor.Gray, ConsoleColor bg = ConsoleColor.Black)
    {
        short attr = ToAttributes(fg, bg);
        for (int i = 0; i < _buffer.Length; i++)
        {
            _buffer[i].UnicodeChar = ' ';
            _buffer[i].Attributes = attr;
        }
    }

    public void WriteTile(int tileX, int tileY, string twoCharTile, ConsoleColor fg, ConsoleColor bg = ConsoleColor.Black)
    {
        int screenX = tileX * 2;
        if (screenX < 0 || screenX + 1 >= _width || tileY < 0 || tileY >= _height) return;

        char c0 = twoCharTile.Length > 0 ? twoCharTile[0] : ' ';
        char c1 = twoCharTile.Length > 1 ? twoCharTile[1] : ' ';
        short attr = ToAttributes(fg, bg);

        int idx = tileY * _width + screenX;
        _buffer[idx].UnicodeChar = c0;
        _buffer[idx].Attributes = attr;
        _buffer[idx + 1].UnicodeChar = c1;
        _buffer[idx + 1].Attributes = attr;
    }

    public void WriteText(int x, int y, string text, ConsoleColor fg = ConsoleColor.White, ConsoleColor bg = ConsoleColor.Black)
    {
        if (y < 0 || y >= _height) return;
        short attr = ToAttributes(fg, bg);
        for (int i = 0; i < text.Length; i++)
        {
            int px = x + i;
            if (px < 0) continue;
            if (px >= _width) break;

            int idx = y * _width + px;
            _buffer[idx].UnicodeChar = text[i];
            _buffer[idx].Attributes = attr;
        }
    }

    public void Present()
    {
        if (_isWindows && _consoleHandle != IntPtr.Zero && _consoleHandle != new IntPtr(-1))
        {
            SmallRect rect = new SmallRect
            {
                Left = 0,
                Top = 0,
                Right = (short)(_width - 1),
                Bottom = (short)(_height - 1)
            };
            WriteConsoleOutputW(
                _consoleHandle,
                _buffer,
                new Coord((short)_width, (short)_height),
                new Coord(0, 0),
                ref rect);
        }
        else
        {
            _fallbackBuilder.Clear();
            _fallbackBuilder.Append("[H");
            for (int y = 0; y < _height; y++)
            {
                int rowOffset = y * _width;
                for (int x = 0; x < _width; x++)
                {
                    _fallbackBuilder.Append(_buffer[rowOffset + x].UnicodeChar);
                }
                if (y < _height - 1) _fallbackBuilder.AppendLine();
            }
            Console.Write(_fallbackBuilder.ToString());
        }
    }

    private static short ToAttributes(ConsoleColor fg, ConsoleColor bg)
    {
        return (short)((int)fg | ((int)bg << 4));
    }

    public void Dispose()
    {
        Console.CursorVisible = true;
        Console.ResetColor();
    }
}
