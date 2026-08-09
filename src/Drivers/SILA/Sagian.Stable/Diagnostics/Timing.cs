// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Diagnostics.Timing
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.LazyFields;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Sagian.Stable.Diagnostics
{
  public class Timing
  {
    private static CustomCreateLazyStruct<double> _Qpf;
    [ThreadStatic]
    private static LazyField<Dictionary<object, long>> _Starts;

    [DllImport("Kernel32.dll")]
    private static extern bool QueryPerformanceCounter(out long lpValue);

    [DllImport("Kernel32.dll")]
    private static extern bool QueryPerformanceFrequency(out long lpValue);

    private static double Qpf => Timing._Qpf.GetValue((Thunk<double>) (() =>
    {
      long lpValue;
      Timing.QueryPerformanceFrequency(out lpValue);
      return (double) lpValue;
    }));

    private static Dictionary<object, long> Starts => Timing._Starts.Value;

    public static void Start(object key)
    {
      long lpValue;
      Timing.QueryPerformanceCounter(out lpValue);
      Timing.Starts[key] = lpValue;
    }

    public static void End(object key, string prefix)
    {
      long num;
      if (!Timing.Starts.TryGetValue(key, out num))
      {
        Trace.WriteLine(string.Format("{0}: unable to find matching Start key", (object) prefix));
      }
      else
      {
        long lpValue;
        Timing.QueryPerformanceCounter(out lpValue);
        Trace.WriteLine(string.Format("{0}: {1,2:N}ms", (object) prefix, (object) (1000.0 * (double) (lpValue - num) / Timing.Qpf)));
        Timing.Starts.Remove(key);
      }
    }
  }
}
