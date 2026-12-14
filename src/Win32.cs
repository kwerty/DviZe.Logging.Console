using System;
using System.Runtime.InteropServices;

namespace Kwerty.DviZe.Logging.Console;

internal static class Win32
{
    //
    // winbase.h
    //

    public const uint STD_OUTPUT_HANDLE = unchecked((uint)-11);

    //
    // processenv.h
    //

    [DllImport("kernel32.dll")]
    public static extern IntPtr GetStdHandle(uint nStdHandle);

    //
    // consoleapi.h
    //

    public const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

    [DllImport("kernel32.dll")]
    public static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll")]
    public static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);
}
