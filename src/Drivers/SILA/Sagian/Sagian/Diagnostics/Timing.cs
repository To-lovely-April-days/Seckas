 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Sagian.Diagnostics
{
  [Tested(true, Exempt = true)]
  [Owner("Jason Parkhurst")]
  public class Timing
  {
    [ThreadStatic]
    private static long qpf;
    [ThreadStatic]
    private static Hashtable _Starts;

    [DllImport("Kernel32.dll")]
    public static extern bool QueryPerformanceCounter(out long lpValue);

    [DllImport("Kernel32.dll")]
    public static extern bool QueryPerformanceFrequency(out long lpValue);

    private static Hashtable Starts
    {
      get
      {
        if (Timing._Starts == null)
          Timing._Starts = new Hashtable();
        return Timing._Starts;
      }
    }

    public static void Start(object key)
    {
      long lpValue;
      Timing.QueryPerformanceCounter(out lpValue);
      Timing.Starts[key] = (object) lpValue;
    }

    public static void End(object key, string prefix)
    {
      if (Timing.qpf == 0L)
        Timing.QueryPerformanceFrequency(out Timing.qpf);
      long lpValue;
      Timing.QueryPerformanceCounter(out lpValue);
      Trace.WriteLine(string.Format("{0}: {1,2:N}ms", (object) prefix, (object) (1000.0 * (double) (lpValue - (long) Timing.Starts[key]) / (double) Timing.qpf)));
      Timing.Starts.Remove(key);
    }
  }
}
