// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Communications.SyncWindow
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Stable.Communications
{
  [Owner("Chris Payne")]
  public class SyncWindow : NativeWindow, IDisposable
  {
    private const int WM_USER = 1024;
    private Hashtable DelegateTable = new Hashtable();
    private int _UniqueKey = 0;

    [DllImport("user32.dll")]
    private static extern IntPtr PostMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    private static extern int GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

    [DllImport("kernel32.dll")]
    private static extern int GetCurrentThreadId();

    private int GetUniqueKey() => ++this._UniqueKey % int.MaxValue;

    protected override void WndProc(ref System.Windows.Forms.Message m)
    {
      if (m.Msg == 1024)
      {
        SyncWindow.DelegateInfo delegateInfo = (SyncWindow.DelegateInfo) null;
        int int32 = m.WParam.ToInt32();
        lock (this)
        {
          if (this.DelegateTable.Contains((object) int32))
          {
            delegateInfo = (SyncWindow.DelegateInfo) this.DelegateTable[(object) int32];
            this.DelegateTable.Remove((object) int32);
          }
        }
        if (delegateInfo == null || (object) delegateInfo.Callback == null)
          return;
        try
        {
          delegateInfo.Result = delegateInfo.Callback.DynamicInvoke(delegateInfo.Args);
        }
        catch (TargetInvocationException ex)
        {
          throw ex.GetBaseException();
        }
      }
      else
        base.WndProc(ref m);
    }

    public SyncWindow() => this.Reset();

    public void Reset()
    {
      lock (this)
      {
        if (this.Handle != IntPtr.Zero)
          this.DestroyHandle();
        this.CreateHandle(new CreateParams());
        this._UniqueKey = 0;
        this.DelegateTable.Clear();
      }
    }

    public void BeginInvoke(Delegate callback, params object[] args)
    {
      lock (this)
      {
        int uniqueKey = this.GetUniqueKey();
        this.DelegateTable[(object) uniqueKey] = (object) new SyncWindow.DelegateInfo(callback, args);
        SyncWindow.PostMessage(this.Handle, 1024, uniqueKey, 0);
      }
    }

    public object Invoke(Delegate callback, params object[] args)
    {
      SyncWindow.DelegateInfo delegateInfo = new SyncWindow.DelegateInfo(callback, args);
      int uniqueKey;
      lock (this)
      {
        uniqueKey = this.GetUniqueKey();
        this.DelegateTable[(object) uniqueKey] = (object) delegateInfo;
      }
      SyncWindow.SendMessage(this.Handle, 1024, uniqueKey, 0);
      return delegateInfo.Result;
    }

    public bool InvokeRequired => SyncWindow.GetCurrentThreadId() != SyncWindow.GetWindowThreadProcessId(this.Handle, out int _);

    public virtual void Dispose()
    {
      if (!(this.Handle != IntPtr.Zero))
        return;
      this.DestroyHandle();
    }

    private class DelegateInfo
    {
      public Delegate Callback;
      public object[] Args;
      public object Result;

      public DelegateInfo(Delegate callback, object[] args)
      {
        this.Callback = callback;
        this.Args = args;
      }
    }
  }
}
