
// Type: Sagian.Controls.MouseSniffer




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using Utilities;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  internal class MouseSniffer : IMessageFilter
  {
    [ThreadStatic]
    private static ArrayList _Managers;
    [ThreadStatic]
    private static MouseSniffer _Sniffer;

    public static ArrayList Managers
    {
      get
      {
        if (MouseSniffer._Managers == null)
          MouseSniffer._Managers = new ArrayList();
        return MouseSniffer._Managers;
      }
    }

    private static void CleanManagerList()
    {
      for (int index = MouseSniffer.Managers.Count - 1; index >= 0; --index)
      {
        if (!((WeakReference) MouseSniffer.Managers[index]).IsAlive)
          MouseSniffer.Managers.RemoveAt(index);
      }
    }

    private static bool AlreadyHaveManager(ToolTipManager manager) => MouseSniffer.IndexOfManager(manager) != -1;

    private static int IndexOfManager(ToolTipManager manager)
    {
      for (int index = MouseSniffer.Managers.Count - 1; index >= 0; --index)
      {
        WeakReference manager1 = (WeakReference) MouseSniffer.Managers[index];
        if (!manager1.IsAlive)
          MouseSniffer.Managers.RemoveAt(index);
        else if (manager1.Target == manager)
          return index;
      }
      return -1;
    }

    public static void AddManager(ToolTipManager manager)
    {
      if (MouseSniffer.Managers.Count == 0)
      {
        MouseSniffer._Sniffer = new MouseSniffer();
        Application.AddMessageFilter((IMessageFilter) MouseSniffer._Sniffer);
      }
      if (MouseSniffer.AlreadyHaveManager(manager))
        return;
      MouseSniffer.Managers.Add((object) new WeakReference((object) manager));
    }

    public static void RemoveManager(ToolTipManager manager)
    {
      int index = MouseSniffer.IndexOfManager(manager);
      if (index != -1)
        MouseSniffer.Managers.RemoveAt(index);
      if (MouseSniffer.Managers.Count != 0 || MouseSniffer._Sniffer == null)
        return;
      Application.RemoveMessageFilter((IMessageFilter) MouseSniffer._Sniffer);
      MouseSniffer._Sniffer = (MouseSniffer) null;
    }

    private MouseEventArgs MakeMouseEventArgs(Message m, Control c)
    {
      Point p = new Point((int) m.LParam);
      ControlUtils.MapToChild(ref c, ref p);
      return new MouseEventArgs(Control.MouseButtons, 0, p.X, p.Y, 0);
    }

    public bool PreFilterMessage(ref Message m)
    {
      Control control = (Control) null;
      switch (m.Msg)
      {
        case 512:
        case 513:
        case 514:
        case 516:
        case 517:
        case 519:
        case 520:
        case 523:
        case 524:
        case 675:
          control = Control.FromHandle(m.HWnd);
          break;
      }
      if (control != null && (m.Msg == 675 || !control.Enabled))
      {
        for (int index = MouseSniffer.Managers.Count - 1; index >= 0; --index)
        {
          ToolTipManager target = (ToolTipManager) ((WeakReference) MouseSniffer.Managers[index]).Target;
          if (target == null)
            MouseSniffer.Managers.RemoveAt(index);
          else if (m.Msg == 675)
          {
            if (target.CurrentToolTipControl != null && !target.CurrentToolTipControl.Enabled)
              target.MouseLeave((object) control, (EventArgs) this.MakeMouseEventArgs(m, control));
          }
          else if (target.ContainsToolTip(control))
          {
            MouseEventArgs e = this.MakeMouseEventArgs(m, control);
            switch (m.Msg)
            {
              case 512:
                target.MouseMove((object) control, e);
                continue;
              case 513:
              case 516:
              case 519:
              case 523:
                target.MouseDown((object) control, e);
                continue;
              case 514:
              case 517:
              case 520:
              case 524:
                target.MouseUp((object) control, e);
                continue;
              default:
                continue;
            }
          }
        }
      }
      return false;
    }
  }
}
