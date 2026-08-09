
// Type: Sagian.Controls.LinkNavigatorHelper




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class LinkNavigatorHelper
  {
    private ArrayList _TextEntries = new ArrayList();
    private LinkNavigatorHelper.LinkEntry _FocusedLink = (LinkNavigatorHelper.LinkEntry) null;
    private HatchStyle _FocusRectHatchStyle = HatchStyle.Percent50;
    private Color _FocusRectColor = SystemColors.ControlText;
    private int _Margin = 8;
    private int _OptimalHeight = 0;
    private Color _DefaultLinkColor = Color.Blue;

    public event StaticLinkClickedEventHandler LinkClicked;

    public event EventHandler FocusedLinkChanged;

    public LinkNavigatorHelper.LinkEntry FocusedLink
    {
      get => this._FocusedLink;
      set
      {
        this._FocusedLink = value;
        this.DoFocusedLinkChanged();
      }
    }

    internal ArrayList TextEntries => this._TextEntries;

    public LinkNavigatorHelper.LinkEntry FirstLink
    {
      get
      {
        LinkNavigatorHelper.LinkEntry[] links = this.Links;
        return links.Length == 0 ? (LinkNavigatorHelper.LinkEntry) null : links[0];
      }
    }

    public LinkNavigatorHelper.LinkEntry LastLink
    {
      get
      {
        LinkNavigatorHelper.LinkEntry[] links = this.Links;
        return links.Length == 0 ? (LinkNavigatorHelper.LinkEntry) null : links[links.Length - 1];
      }
    }

    public int Margin
    {
      get => this._Margin;
      set
      {
        if (value == this._Margin)
          return;
        this._Margin = value;
      }
    }

    public string Text
    {
      get
      {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (LinkNavigatorHelper.TextEntry textEntry in this._TextEntries)
          stringBuilder.Append(textEntry.Text);
        return stringBuilder.ToString();
      }
    }

    public int OptimalHeight => this._OptimalHeight;

    public Color DefaultLinkColor
    {
      get => this._DefaultLinkColor;
      set
      {
        if (!(value != this._DefaultLinkColor))
          return;
        this._DefaultLinkColor = value;
      }
    }

    internal LinkNavigatorHelper.LinkEntry[] Links
    {
      get
      {
        ArrayList arrayList = new ArrayList();
        foreach (LinkNavigatorHelper.TextEntry textEntry in this._TextEntries)
        {
          if (textEntry is LinkNavigatorHelper.LinkEntry)
            arrayList.Add((object) (LinkNavigatorHelper.LinkEntry) textEntry);
        }
        return (LinkNavigatorHelper.LinkEntry[]) arrayList.ToArray(typeof (LinkNavigatorHelper.LinkEntry));
      }
    }

    internal void AddEntry(LinkNavigatorHelper.TextEntry entry) => this._TextEntries.Add((object) entry);

    public void AddText(string text, Font font, Color color) => this.AddEntry(new LinkNavigatorHelper.TextEntry(text, font, color));

    public LinkNavigatorHelper.LinkEntry AddLink(
      string text,
      Font font,
      Color color)
    {
      return this.AddLink(text, font, color, (Delegate) null, (object[]) null);
    }

    public LinkNavigatorHelper.LinkEntry AddLink(
      string text,
      Font font,
      Delegate callback,
      params object[] args)
    {
      return this.AddLink(text, font, this.DefaultLinkColor, callback, args);
    }

    public LinkNavigatorHelper.LinkEntry AddLink(
      string text,
      Font font,
      Color color,
      Delegate callback,
      params object[] args)
    {
      LinkNavigatorHelper.LinkEntry entry = new LinkNavigatorHelper.LinkEntry(this.Links.Length, text, font, color, callback, args);
      entry.StartIndex = this.Text.Length;
      this.AddEntry((LinkNavigatorHelper.TextEntry) entry);
      return entry;
    }

    public LinkNavigatorHelper.ImageEntry AddImage(Image image, Font font)
    {
      LinkNavigatorHelper.ImageEntry entry = new LinkNavigatorHelper.ImageEntry(image, font);
      this.AddEntry((LinkNavigatorHelper.TextEntry) entry);
      return entry;
    }

    protected void DoFocusedLinkChanged()
    {
      if (this.FocusedLinkChanged == null)
        return;
      this.FocusedLinkChanged((object) this, EventArgs.Empty);
    }

    public void ChangeLinkColor(int linkStartIndex, Color newColor)
    {
      LinkNavigatorHelper.LinkEntry link = this.FindLink(linkStartIndex);
      if (link == null)
        return;
      link.Color = newColor;
    }

    public LinkNavigatorHelper.LinkEntry FindLink(int startIndex)
    {
      foreach (LinkNavigatorHelper.LinkEntry link in this.Links)
      {
        if (link.StartIndex == startIndex)
          return link;
      }
      return (LinkNavigatorHelper.LinkEntry) null;
    }

    public void Clear() => this._TextEntries.Clear();

    public void SetFocusedLink(int linkNumber)
    {
      LinkNavigatorHelper.LinkEntry[] links = this.Links;
      if (linkNumber >= 0 && linkNumber < links.Length)
        this.FocusedLink = links[linkNumber];
      else
        this.FocusedLink = links[links.Length - 1];
    }

    public bool IsOnLink(Point p)
    {
      foreach (LinkNavigatorHelper.TextEntry textEntry in this.TextEntries)
      {
        if (textEntry is LinkNavigatorHelper.LinkEntry && textEntry.Contains(p))
          return true;
      }
      return false;
    }

    public void TabToPreviousLink()
    {
      LinkNavigatorHelper.LinkEntry[] links = this.Links;
      bool flag = this._FocusedLink == null;
      for (int index = links.Length - 1; index >= 0; --index)
      {
        if (flag)
        {
          this.FocusedLink = links[index];
          flag = false;
          break;
        }
        if (links[index] == this._FocusedLink)
          flag = true;
      }
      if (!flag || this.Links.Length <= 0)
        return;
      this.FocusedLink = links[links.Length - 1];
    }

    public void TabToNextLink()
    {
      bool flag = this._FocusedLink == null;
      foreach (LinkNavigatorHelper.LinkEntry link in this.Links)
      {
        if (flag)
        {
          this.FocusedLink = link;
          flag = false;
          break;
        }
        if (link == this._FocusedLink)
          flag = true;
      }
      if (!flag || this.Links.Length <= 0)
        return;
      this.FocusedLink = this.Links[0];
    }

    public void FireLinkClickedEvent(LinkNavigatorHelper.LinkEntry e) => this.OnLinkClicked(new StaticLinkClickedEventArgs(e));

    public void FireLinkClickedEvent(Point loc)
    {
      foreach (LinkNavigatorHelper.TextEntry textEntry in this.TextEntries)
      {
        if (textEntry is LinkNavigatorHelper.LinkEntry && textEntry.Contains(loc))
        {
          this.OnLinkClicked(new StaticLinkClickedEventArgs((LinkNavigatorHelper.LinkEntry) textEntry));
          break;
        }
      }
    }

    protected virtual void OnLinkClicked(StaticLinkClickedEventArgs e)
    {
      this.FocusedLink = e.LinkEntry;
      if (e.LinkEntry.Callback != (Delegate) null)
        e.LinkEntry.Callback.DynamicInvoke(e.LinkEntry.Args);
      if (this.LinkClicked == null)
        return;
      this.LinkClicked((object) this, e);
    }

    public void DrawTextCentered(
      Graphics g,
      Rectangle myArea,
      Font font,
      Color backColor,
      bool drawFocusRect)
    {
      SizeF sizeF = g.MeasureString(this.Text, font, myArea.Width - this.Margin * 2, new StringFormat(StringFormat.GenericTypographic)
      {
        LineAlignment = StringAlignment.Center
      });
      int num1 = Math.Min(this.Margin * 2, myArea.Width - (int) sizeF.Width);
      int num2 = myArea.Height - (int) sizeF.Height;
      RectangleF rectangleF = new RectangleF((float) (myArea.X + num1 / 2), (float) (myArea.Y + num2 / 2), (float) (myArea.Width - num1 / 2), (float) (myArea.Height - num1 / 2));
      LinkNavigatorHelper.TextRenderCookie cookie = new LinkNavigatorHelper.TextRenderCookie(rectangleF);
      foreach (LinkNavigatorHelper.TextEntry textEntry in this._TextEntries)
      {
        textEntry.DoRenderText(g, rectangleF, cookie);
        if (textEntry == this._FocusedLink && drawFocusRect)
          textEntry.RenderFocusRectangle(g, this._FocusRectHatchStyle, this._FocusRectColor, backColor);
      }
    }

    public void CalculateCenteredTextAreas(Rectangle myArea, Font font)
    {
      using (Bitmap bitmap = new Bitmap(10, 10))
      {
        using (Graphics g = Graphics.FromImage((Image) bitmap))
          this.DrawTextCentered(g, myArea, font, Color.White, false);
      }
    }

    public LinkNavigatorHelper.TextEntry TextAtPoint(Point p)
    {
      foreach (LinkNavigatorHelper.TextEntry textEntry in this._TextEntries)
      {
        if (textEntry.Contains(p))
          return textEntry;
      }
      return (LinkNavigatorHelper.TextEntry) null;
    }

    public void DrawTo(Graphics g, Rectangle myArea, Font font, Color backColor)
    {
      g.FillRectangle((Brush) new SolidBrush(backColor), 0, 0, myArea.Width, myArea.Height);
      g.MeasureString(this.Text, font, myArea.Width - this.Margin, StringFormat.GenericTypographic);
      RectangleF rectangleF = new RectangleF((float) (myArea.X + this.Margin), (float) (myArea.Y + this.Margin), (float) (myArea.Width - this.Margin * 2), (float) (myArea.Height - this.Margin * 2));
      LinkNavigatorHelper.TextRenderCookie cookie = new LinkNavigatorHelper.TextRenderCookie(rectangleF);
      foreach (LinkNavigatorHelper.TextEntry textEntry in this._TextEntries)
      {
        textEntry.DoRenderText(g, rectangleF, cookie);
        if (textEntry == this._FocusedLink)
          textEntry.RenderFocusRectangle(g, this._FocusRectHatchStyle, this._FocusRectColor, backColor);
      }
      this._OptimalHeight = (int) Math.Ceiling((double) cookie.NewLineOffset + (double) (this.Margin * 2));
    }

    public class TextRenderCookie
    {
      public PointF TextStart;
      public float NewLineOffset;

      public TextRenderCookie(RectangleF rf)
      {
        this.TextStart = rf.Location;
        this.NewLineOffset = 0.0f;
      }
    }

    public class TextEntry
    {
      private string _Text;
      private Font _Font;
      private Color _Color;
      private ArrayList _Regions;
      private object _Tag;

      public TextEntry(string text, Font font, Color color)
      {
        this._Text = text;
        this._Font = font;
        this._Color = color;
        this._Regions = new ArrayList();
      }

      public string Text
      {
        get => this._Text;
        set => this._Text = value;
      }

      public object Tag
      {
        get => this._Tag;
        set => this._Tag = value;
      }

      public Font Font
      {
        get => this._Font;
        set => this._Font = value;
      }

      public Color Color
      {
        get => this._Color;
        set => this._Color = value;
      }

      public RectangleF BoundingRegion
      {
        get
        {
          if (this._Regions.Count == 0)
            return RectangleF.Empty;
          RectangleF a = (RectangleF) this._Regions[0];
          foreach (RectangleF region in this._Regions)
            a = RectangleF.Union(a, region);
          return a;
        }
      }

      public virtual bool Contains(Point p)
      {
        foreach (RectangleF region in this._Regions)
        {
          if (region.Contains((PointF) p))
            return true;
        }
        return false;
      }

      internal void RenderFocusRectangle(
        Graphics g,
        HatchStyle hatchStyle,
        Color foreColor,
        Color backColor)
      {
        foreach (RectangleF region in this._Regions)
        {
          region.Inflate(1f, 1f);
          ++region.Y;
          --region.Height;
          using (HatchBrush hatchBrush = new HatchBrush(hatchStyle, foreColor, backColor))
          {
            using (Pen pen = new Pen((Brush) hatchBrush))
              g.DrawRectangle(pen, region.X, region.Y, region.Width, region.Height);
          }
        }
      }

      internal void DoRenderText(
        Graphics g,
        RectangleF area,
        LinkNavigatorHelper.TextRenderCookie cookie)
      {
        this.RenderText(g, area, cookie);
      }

      protected virtual void RenderText(
        Graphics g,
        RectangleF area,
        LinkNavigatorHelper.TextRenderCookie cookie)
      {
        this.RenderText(this._Text, g, area, cookie);
      }

      protected void RenderText(
        string text,
        Graphics g,
        RectangleF area,
        LinkNavigatorHelper.TextRenderCookie cookie)
      {
        this._Regions.Clear();
        TextRendering.RenderText(text, g, this._Font, (Brush) new SolidBrush(this._Color), area, ref cookie.TextStart, ref cookie.NewLineOffset, this._Regions);
      }
    }

    public class LinkEntry : LinkNavigatorHelper.TextEntry
    {
      private Delegate _Callback;
      private object[] _Args;
      private int _StartIndex;
      private string _Tooltip = string.Empty;
      private int _LinkNumber;

      public LinkEntry(int linkNum, string text, Font font, Color color)
        : base(text, font, color)
      {
        this._LinkNumber = linkNum;
        this._Callback = (Delegate) null;
      }

      public LinkEntry(
        int linkNum,
        string text,
        Font font,
        Color color,
        Delegate callback,
        params object[] args)
        : base(text, font, color)
      {
        this._LinkNumber = linkNum;
        this._Callback = callback;
        this._Args = args;
      }

      public int LinkNumber => this._LinkNumber;

      public int StartIndex
      {
        get => this._StartIndex;
        set => this._StartIndex = value;
      }

      public Delegate Callback
      {
        get => this._Callback;
        set => this._Callback = value;
      }

      public object[] Args => this._Args;

      public string Tooltip
      {
        get => this._Tooltip;
        set => this._Tooltip = value;
      }

      protected override void RenderText(
        Graphics g,
        RectangleF area,
        LinkNavigatorHelper.TextRenderCookie cookie)
      {
        StringBuilder stringBuilder = new StringBuilder(this.Text.Length * 2);
        foreach (char ch in this.Text)
        {
          stringBuilder.Append('&');
          stringBuilder.Append(ch);
        }
        this.RenderText(stringBuilder.ToString(), g, area, cookie);
      }
    }

    public class ImageEntry : LinkNavigatorHelper.TextEntry
    {
      private Image _Image;

      public ImageEntry(Image img, Font font)
        : base(string.Empty, font, Color.Transparent)
      {
        this._Image = img;
      }

      public Image Image => this._Image;

      protected override void RenderText(
        Graphics g,
        RectangleF area,
        LinkNavigatorHelper.TextRenderCookie cookie)
      {
        if ((double) cookie.TextStart.X + (double) this._Image.Width > (double) area.Right)
        {
          cookie.NewLineOffset = Math.Max(cookie.NewLineOffset, cookie.TextStart.Y - area.Top + (float) this._Image.Height);
          cookie.TextStart = new PointF(area.Left, area.Top + cookie.NewLineOffset);
        }
        g.DrawImageUnscaled(this._Image, Point.Round(cookie.TextStart));
        cookie.TextStart = new PointF(cookie.TextStart.X + (float) this._Image.Width, cookie.TextStart.Y);
        cookie.NewLineOffset = Math.Max(cookie.NewLineOffset, (float) this._Image.Height);
        base.RenderText(g, area, cookie);
      }
    }
  }
}
