 
using System;
using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  internal class GridParameters
  {
    public int ResourceBorderPadding = 20;
    public int ResourceBoxWidth = 100;
    public int RowHeight = 60;
    public int BaseCellWidth = 50;
    public double PixelsPerMinute = 10.0;
    public int ColumnSeparation = 70;
    public int RowSeparation = 35;
    public int GlowPixels = 8;
    public int ShadowPixels = 5;
    public int BumpPixels = 2;
    public float FontSize = 8f;

    public int Scale(int val, double scale) => (int) ((double) val * scale);

    public void Apply(QueueBox q, double scale)
    {
      q._resourceBorderPadding = this.Scale(this.ResourceBorderPadding, scale);
      q._resourceBoxWidth = this.Scale(this.ResourceBoxWidth, scale);
      q._baseCellWidth = this.Scale(this.BaseCellWidth, scale);
      q._rowHeight = this.Scale(this.RowHeight, scale);
      q._pixelsPerMinute = this.PixelsPerMinute * scale;
      q._columnSeparation = this.Scale(this.ColumnSeparation, scale);
      q._rowSeparation = this.Scale(this.RowSeparation, scale);
      q._glowPixels = this.Scale(this.GlowPixels, scale);
      q._shadowPixels = this.Scale(this.ShadowPixels, scale);
      q._bumpPixels = this.Scale(this.BumpPixels, scale);
      if (q._bumpPixels <= 0 && this.BumpPixels > 0)
        q._bumpPixels = 1;
      q._shadowPixels = Math.Max(q._bumpPixels + 1, q._shadowPixels);
      float emSize = !q._scaleFont ? this.FontSize : (float) Math.Max((double) this.FontSize * scale, (double) q._minFontSize);
      q.Font = new Font(q.Font.FontFamily, emSize, q.Font.Style, q.Font.Unit, q.Font.GdiCharSet, q.Font.GdiVerticalFont);
    }

    public void Retrieve(QueueBox q)
    {
      this.ResourceBorderPadding = q._resourceBorderPadding;
      this.ResourceBoxWidth = q._resourceBoxWidth;
      this.RowHeight = q._rowHeight;
      this.BaseCellWidth = q._baseCellWidth;
      this.PixelsPerMinute = q._pixelsPerMinute;
      this.ColumnSeparation = q._columnSeparation;
      this.RowSeparation = q._rowSeparation;
      this.GlowPixels = q._glowPixels;
      this.ShadowPixels = q._shadowPixels;
      this.BumpPixels = q._bumpPixels;
      this.FontSize = q.Font.SizeInPoints;
    }
  }
}
