 

using Sagian.TestingFramework;
using System;
using System.Runtime.InteropServices;

namespace Sagian.ConsoleUtils
{
  [Owner("Jason Parkhurst")]
  public class ConsoleTools
  {
    private const int STD_INPUT_HANDLE = -10;
    private const int STD_OUTPUT_HANDLE = -11;
    private const int STD_ERROR_HANDLE = -12;

    private ConsoleTools()
    {
    }

    public static bool FindArg(string sArgToFind, string[] Args)
    {
      foreach (string strB in Args)
      {
        if (string.Compare(sArgToFind, strB, true) == 0)
          return true;
      }
      return false;
    }

    public static string FindPrefixArg(string sKey, string[] args, string defaultVal)
    {
      foreach (string str in args)
      {
        if (str.ToLower().StartsWith((sKey + "=").ToLower()))
          return str.Substring(sKey.Length + 1, str.Length - sKey.Length - 1);
      }
      return defaultVal;
    }

    [DllImport("Kernel32.dll")]
    private static extern int GetConsoleProcessList([MarshalAs(UnmanagedType.LPArray)] int[] pBuffer, int count);

    public static bool LaunchedFromCommandPrompt => ConsoleTools.GetConsoleProcessList(new int[2], 2) > 1;

    [DllImport("Kernel32.dll")]
    public static extern bool FreeConsole();

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleScreenBufferInfo(
      IntPtr hConsoleOutput,
      ref ConsoleTools.CONSOLE_SCREEN_BUFFER_INFO lpConsoleScreenBufferInfo);

    public static int GetConsoleWidth()
    {
      IntPtr stdHandle = ConsoleTools.GetStdHandle(-11);
      ConsoleTools.CONSOLE_SCREEN_BUFFER_INFO lpConsoleScreenBufferInfo = new ConsoleTools.CONSOLE_SCREEN_BUFFER_INFO();
      return ConsoleTools.GetConsoleScreenBufferInfo(stdHandle, ref lpConsoleScreenBufferInfo) ? (int) lpConsoleScreenBufferInfo.srWindow.Right - (int) lpConsoleScreenBufferInfo.srWindow.Left + 1 : 80;
    }

    private struct COORD
    {
      private short X;
      private short Y;
    }

    private struct SMALL_RECT
    {
      public short Left;
      public short Top;
      public short Right;
      public short Bottom;
    }

    private struct CONSOLE_SCREEN_BUFFER_INFO
    {
      public ConsoleTools.COORD dwSize;
      public ConsoleTools.COORD dwCursorPosition;
      public short wAttributes;
      public ConsoleTools.SMALL_RECT srWindow;
      public ConsoleTools.COORD dwMaximumWindowSize;
    }
  }
}
