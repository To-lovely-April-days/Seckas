
// Type: Sagian.Controls.TextRendering




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Text;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class TextRendering
  {
    private static char[] _Whitespace = new char[4]
    {
      ' ',
      '\t',
      '\r',
      '\n'
    };

    private TextRendering()
    {
    }

    public static char[] Whitespace => TextRendering._Whitespace;

    public static void RenderText(
      string text,
      Graphics graphics,
      Font font,
      Brush brush,
      RectangleF layoutArea,
      ref PointF textStart,
      ref float newLineOffset)
    {
      TextRendering.RenderText(text, graphics, font, brush, layoutArea, ref textStart, ref newLineOffset, (ArrayList) null, false);
    }

    public static void RenderText(
      string text,
      Graphics graphics,
      Font font,
      Brush brush,
      RectangleF layoutArea,
      ref PointF textStart,
      ref float newLineOffset,
      ArrayList textRegions)
    {
      textRegions.Clear();
      TextRendering.RenderText(text, graphics, font, brush, layoutArea, ref textStart, ref newLineOffset, textRegions, textRegions != null);
    }

    private static void RenderText(
      string text,
      Graphics graphics,
      Font font,
      Brush brush,
      RectangleF layoutArea,
      ref PointF textStart,
      ref float newLineOffset,
      ArrayList textRegions,
      bool calcRects)
    {
      if ((double) textStart.Y > (double) layoutArea.Bottom || text == "")
        return;
      using (StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic))
      {
        stringFormat.Trimming = StringTrimming.Word;
        stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
        stringFormat.HotkeyPrefix = HotkeyPrefix.Show;
        if ((double) textStart.X > (double) layoutArea.Right)
        {
          textStart.X = layoutArea.Left;
          textStart.Y = layoutArea.Top + newLineOffset;
          text = text.TrimStart(' ');
        }
        RectangleF layoutRectangle = new RectangleF(textStart.X, textStart.Y, layoutArea.Right - textStart.X, layoutArea.Bottom - textStart.Y);
        int charactersFitted;
        int linesFilled;
        SizeF size = graphics.MeasureString(text, font, layoutRectangle.Size, stringFormat, out charactersFitted, out linesFilled);
        if (linesFilled == 1)
        {
          if (calcRects)
            textRegions.Add((object) new RectangleF(textStart, size));
          if (text.Length >= 2 && text[text.Length - 2] == '\r' && text[text.Length - 1] == '\n')
          {
            newLineOffset = textStart.Y - layoutArea.Top + font.GetHeight(graphics);
            textStart.X = layoutArea.Left;
            textStart.Y = layoutArea.Top + newLineOffset;
          }
          else
          {
            textStart.X += size.Width;
            newLineOffset = Math.Max(newLineOffset, textStart.Y - layoutArea.Top + font.GetHeight(graphics));
          }
          graphics.DrawString(text, font, brush, layoutRectangle, stringFormat);
        }
        else
        {
          int num = 0;
          if (linesFilled == 2)
          {
            int length = charactersFitted;
            while (linesFilled > 1)
            {
              num = length - 1;
              length = text.LastIndexOfAny(TextRendering.Whitespace, num);
              if (length <= 0)
              {
                newLineOffset = textStart.Y - layoutArea.Top + font.GetHeight(graphics);
                textStart.X = layoutArea.Left;
                textStart.Y = layoutArea.Top + newLineOffset;
                TextRendering.RenderText(text.TrimStart(' '), graphics, font, brush, layoutArea, ref textStart, ref newLineOffset, textRegions, calcRects);
                return;
              }
              SizeF sizeF = graphics.MeasureString(text.Substring(0, length), font, layoutRectangle.Size, stringFormat, out charactersFitted, out linesFilled);
              if (linesFilled == 1)
              {
                size = sizeF;
                num = length;
              }
            }
          }
          else
          {
            int length = text.IndexOfAny(TextRendering.Whitespace, num + 1);
            graphics.MeasureString(length < 0 ? text : text.Substring(0, length), font, layoutRectangle.Size, stringFormat, out charactersFitted, out linesFilled);
            if (linesFilled != 1 || length < 0)
            {
              newLineOffset = textStart.Y - layoutArea.Top + font.GetHeight(graphics);
              textStart.X = layoutArea.Left;
              textStart.Y = layoutArea.Top + newLineOffset;
              TextRendering.RenderText(text.TrimStart(' '), graphics, font, brush, layoutArea, ref textStart, ref newLineOffset, textRegions, calcRects);
              return;
            }
            while (linesFilled < 2)
            {
              num = length;
              length = text.IndexOfAny(TextRendering.Whitespace, num + 1);
              if (length >= 0)
              {
                SizeF sizeF = graphics.MeasureString(text.Substring(0, length), font, layoutRectangle.Size, stringFormat, out charactersFitted, out linesFilled);
                if (linesFilled == 1)
                  size = sizeF;
              }
              else
                break;
            }
          }
          if (calcRects)
            textRegions.Add((object) new RectangleF(textStart, size));
          graphics.DrawString(text.Substring(0, num), font, brush, layoutRectangle, stringFormat);
          newLineOffset = Math.Max(newLineOffset, textStart.Y - layoutArea.Top + font.GetHeight(graphics));
          textStart.X = layoutArea.Left;
          textStart.Y = layoutArea.Top + newLineOffset;
          TextRendering.RenderText(text.Substring(num + 1), graphics, font, brush, layoutArea, ref textStart, ref newLineOffset, textRegions, calcRects);
        }
      }
    }
  }
}
