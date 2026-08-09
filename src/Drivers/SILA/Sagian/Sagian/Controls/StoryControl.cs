
// Type: Sagian.Controls.StoryControl




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class StoryControl : RichTextBox
  {
    private LinkHash Links;
    private Container components = (Container) null;

    public event StoryControl.LinkClickEventHandler OnLinkClick;

    public StoryControl()
    {
      this.InitializeComponent();
      this.Links = new LinkHash();
    }

    public void ClearLinks() => this.Links.Clear();

    public void RemoveLink(int StartingPos)
    {
      LinkRecord byStartingPos = this.Links.GetByStartingPos(StartingPos);
      if (byStartingPos == null)
        return;
      this.Links.Remove(byStartingPos);
    }

    public void SetAsStoryLink(string s) => this.SetAsStoryLink(s, (Delegate) null, (object[]) null);

    public void SetAsStoryLink(string s, object xtraInfo)
    {
      int num = 0;
      while (num >= 0 && num < this.Text.Length)
      {
        num = this.Find(s, num + 1, RichTextBoxFinds.NoHighlight);
        if (num >= 0)
        {
          this.Links.AddLink(num, xtraInfo);
          this.DoLinking(num, s.Length);
        }
      }
    }

    public void SetAsStoryLink(string s, Delegate func, params object[] args)
    {
      int num = 0;
      while (num >= 0 && num < this.Text.Length)
      {
        num = this.Find(s, num + 1, RichTextBoxFinds.NoHighlight);
        if (num >= 0)
        {
          this.Links.AddLink(num, func, args);
          this.DoLinking(num, s.Length);
        }
      }
    }

    public void SetAsStoryLink(int startIndex, int length) => this.SetAsStoryLink(startIndex, length, (Delegate) null, new object[0]);

    public void SetAsStoryLink(int startIndex, int length, object xtraInfo)
    {
      this.Links.AddLink(startIndex, xtraInfo);
      this.DoLinking(startIndex, length);
    }

    public void SetAsStoryLink(int startIndex, int length, Delegate func, params object[] args)
    {
      this.Links.AddLink(startIndex, func, args);
      this.DoLinking(startIndex, length);
    }

    public void AppendLink(string linkText)
    {
      int length = this.Text.Length;
      this.AppendText(linkText);
      this.Links.AddLink(length, (Delegate) null, (object[]) null);
      this.DoLinking(length, linkText.Length);
    }

    public void AppendLink(string linkText, object xtraInfo)
    {
      int length = this.Text.Length;
      this.AppendText(linkText);
      this.Links.AddLink(length, xtraInfo);
      this.DoLinking(length, linkText.Length);
    }

    public void AppendLink(string linkText, Delegate func, params object[] args)
    {
      int length = this.Text.Length;
      this.AppendText(linkText);
      this.Links.AddLink(length, func, args);
      this.DoLinking(length, linkText.Length);
    }

    private void DoLinking(int startIndex, int length)
    {
      this.SelectionStart = startIndex;
      this.SelectionLength = length;
      NativeMethods.CHARFORMAT2 lParam = new NativeMethods.CHARFORMAT2();
      lParam.cbSize = Marshal.SizeOf((object) lParam);
      lParam.dwMask = 32;
      lParam.dwEffects = 32;
      NativeMethods.SendMessage(this.Handle, 1092, 1, ref lParam);
      this.SelectionLength = 0;
    }

    public int FindOnLine(int lineNum, string s)
    {
      if (lineNum >= this.Lines.Length)
        return -1;
      int start = 0;
      for (int index = 0; index < lineNum; ++index)
        start = this.Lines[index].Length + 1;
      return this.Find(s, start, start + this.Lines[lineNum].Length, RichTextBoxFinds.NoHighlight);
    }

    protected override void WndProc(ref Message m)
    {
      if (m.Msg == 8270)
      {
        if (((NativeMethods.NMHDR) m.GetLParam(typeof (NativeMethods.NMHDR))).code == 1803U)
        {
          NativeMethods.ENLINK lparam = (NativeMethods.ENLINK) m.GetLParam(typeof (NativeMethods.ENLINK));
          if (lparam.msg == 513)
          {
            int cpMin = lparam.chrg.cpMin;
            int num = lparam.chrg.cpMax - cpMin;
            this.DoLinkClicked(new StoryControl.LinkClickEventArgs(cpMin, num, this.Text.Substring(cpMin, num), (object) null));
          }
          else
            base.WndProc(ref m);
        }
        else
          base.WndProc(ref m);
      }
      else
        base.WndProc(ref m);
    }

    private void DoLinkClicked(StoryControl.LinkClickEventArgs args)
    {
      LinkRecord byStartingPos = this.Links.GetByStartingPos(args.startIndex);
      if (byStartingPos.SimpleFunction != (Delegate) null)
      {
        try
        {
          byStartingPos.SimpleFunction.DynamicInvoke(byStartingPos.args);
        }
        catch (TargetInvocationException ex)
        {
          throw ex.GetBaseException();
        }
      }
      if (this.OnLinkClick == null)
        return;
      this.OnLinkClick((object) this, new StoryControl.LinkClickEventArgs(args.startIndex, args.endIndex, args.linkText, byStartingPos.xtraInfo));
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.Name = nameof (StoryControl);
      this.Size = new Size(296, 232);
    }

    public class LinkClickEventArgs : EventArgs
    {
      public readonly int startIndex;
      public readonly int endIndex;
      public readonly string linkText;
      public readonly object spareInfo;

      public LinkClickEventArgs(int startIndex, int endIndex, string linkText, object spareInfo)
      {
        this.startIndex = startIndex;
        this.endIndex = endIndex;
        this.linkText = linkText;
        this.spareInfo = spareInfo;
      }
    }

    public delegate void LinkClickEventHandler(object sender, StoryControl.LinkClickEventArgs args);
  }
}
