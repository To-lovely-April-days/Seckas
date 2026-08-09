 

using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Sagian.Geometry
{
  [Owner("Rachel York")]
  [TestOwner("REY")]
  public class ScreenMatrix
  {
    private Matrix toScreenMatrix = new Matrix();
    private Matrix toPhysicalMatrix = new Matrix();
    private ResizeAlgorithm autoSize = ResizeAlgorithm.None;
    private float percentAutoSize = 100f;
    private RectangleF physicalSize = RectangleF.Empty;
    private Rectangle screenSize = Rectangle.Empty;

    private void ValidateSize(RectangleF rect, string name)
    {
      if (rect == RectangleF.Empty)
        throw new ArgumentException(name + " size cannot be empty");
      if ((double) rect.Width == 0.0)
        throw new ArgumentException(name + " width cannot be 0");
      if ((double) rect.Height == 0.0)
        throw new ArgumentException(name + " height cannot be 0");
    }

    protected void RecalculateMatrix()
    {
      if (this.AutoSize == ResizeAlgorithm.None)
        return;
      RectangleF physicalSize = this.PhysicalSize;
      if (float.IsInfinity(physicalSize.Width))
        return;
      physicalSize = this.PhysicalSize;
      if (float.IsInfinity(physicalSize.Height))
        return;
      float num1 = this.PercentAutoSize / 100f;
      double num2 = (double) num1;
      double width1 = (double) this.ScreenSize.Width;
      physicalSize = this.PhysicalSize;
      double width2 = (double) physicalSize.Width;
      double num3 = width1 / width2;
      float num4 = (float) (num2 * num3);
      double num5 = (double) num1;
      double height1 = (double) this.ScreenSize.Height;
      physicalSize = this.PhysicalSize;
      double height2 = (double) physicalSize.Height;
      double num6 = height1 / height2;
      float num7 = (float) (num5 * num6);
      if (this.AutoSize == ResizeAlgorithm.ResizeConstrained)
      {
        num4 = Math.Min(num4, num7);
        num7 = num4;
      }
      Matrix matrix1 = new Matrix();
      double num8 = (double) num4;
      physicalSize = this.PhysicalSize;
      double width3 = (double) physicalSize.Width;
      float num9 = (float) (num8 * width3);
      double num10 = (double) num7;
      physicalSize = this.PhysicalSize;
      double height3 = (double) physicalSize.Height;
      float num11 = (float) (num10 * height3);
      double num12 = (double) this.ScreenSize.Width / (double) num1;
      double num13 = (double) this.ScreenSize.Height / (double) num1;
      Rectangle screenSize = this.ScreenSize;
      float offsetX1 = (float) (((double) screenSize.Width - (double) num9) / 2.0);
      screenSize = this.ScreenSize;
      float offsetY1 = (float) (((double) screenSize.Height - (double) num11) / 2.0);
      matrix1.Translate(offsetX1, offsetY1);
      matrix1.Scale(num4, num7);
      Matrix matrix2 = matrix1;
      physicalSize = this.PhysicalSize;
      double offsetX2 = -(double) physicalSize.X;
      physicalSize = this.PhysicalSize;
      double offsetY2 = -(double) physicalSize.Y;
      matrix2.Translate((float) offsetX2, (float) offsetY2);
      this.ToScreenMatrix = matrix1;
    }

    public event EventHandler MatrixChanged;

    protected virtual void OnMatrixChanged()
    {
      if (this.MatrixChanged == null)
        return;
      this.MatrixChanged((object) this, EventArgs.Empty);
    }

    public PointF PhysicalToScreenOffset => new PointF(this.toScreenMatrix.Elements[4], this.toScreenMatrix.Elements[5]);

    public float PhysicalToScreenScaleX => this.toScreenMatrix.Elements[0];

    public float PhysicalToScreenScaleY => this.toScreenMatrix.Elements[3];

    public Matrix ToScreenMatrix
    {
      get => this.toScreenMatrix;
      set
      {
        Matrix matrix = value.Clone();
        this.toScreenMatrix = value;
        matrix.Invert();
        this.toPhysicalMatrix = matrix;
        this.OnMatrixChanged();
      }
    }

    public Matrix ToPhysicalMatrix => this.toPhysicalMatrix;

    public ResizeAlgorithm AutoSize
    {
      get => this.autoSize;
      set
      {
        this.autoSize = value;
        if (value == ResizeAlgorithm.None)
          return;
        this.ValidateSize((RectangleF) this.ScreenSize, "ScreenSize");
        this.ValidateSize(this.PhysicalSize, "PhysicalSize");
        this.RecalculateMatrix();
      }
    }

    public float PercentAutoSize
    {
      get => this.percentAutoSize;
      set
      {
        if ((double) this.PercentAutoSize == 0.0)
        {
          this.AutoSize = ResizeAlgorithm.None;
        }
        else
        {
          this.percentAutoSize = value;
          this.RecalculateMatrix();
        }
      }
    }

    public RectangleF PhysicalSize
    {
      get => this.physicalSize;
      set
      {
        if (value == this.physicalSize)
          return;
        this.physicalSize = value;
        if (this.AutoSize == ResizeAlgorithm.None)
          return;
        this.ValidateSize(value, nameof (PhysicalSize));
        this.RecalculateMatrix();
      }
    }

    public Rectangle ScreenSize
    {
      get => this.screenSize;
      set
      {
        if (value == this.screenSize)
          return;
        this.screenSize = value;
        if (this.AutoSize == ResizeAlgorithm.None)
          return;
        this.ValidateSize((RectangleF) value, nameof (ScreenSize));
        this.RecalculateMatrix();
      }
    }

    public ScreenMatrix(Matrix M) => this.ToScreenMatrix = M;

    public ScreenMatrix()
    {
    }

    public ScreenMatrix(Rectangle ScreenSize, RectangleF PhysicalSize, float PercentResize)
    {
      this.ScreenSize = ScreenSize;
      this.PhysicalSize = PhysicalSize;
      this.PercentAutoSize = PercentResize;
    }

    public Rectangle TranslateRectToScreen(RectangleF physicalRect)
    {
      PointF[] pts = new PointF[2]
      {
        new PointF(physicalRect.Left, physicalRect.Top),
        new PointF(physicalRect.Right, physicalRect.Bottom)
      };
      this.ToScreenMatrix.TransformPoints(pts);
      return new Rectangle((int) pts[0].X, (int) pts[0].Y, (int) ((double) pts[1].X - (double) pts[0].X), (int) ((double) pts[1].Y - (double) pts[0].Y));
    }

    public RectangleF TranslateRectToPhysical(Rectangle screenRect)
    {
      PointF[] pts = new PointF[2]
      {
        new PointF((float) screenRect.Left, (float) screenRect.Top),
        new PointF((float) screenRect.Right, (float) screenRect.Bottom)
      };
      this.ToPhysicalMatrix.TransformPoints(pts);
      return new RectangleF(pts[0].X, pts[0].Y, pts[1].X - pts[0].X, pts[1].Y - pts[0].Y);
    }

    public Point[] TranslatePointsToScreen(PointF[] physicalPts)
    {
      this.ToScreenMatrix.TransformPoints(physicalPts);
      Point[] screen = new Point[physicalPts.Length];
      for (int index = 0; index < physicalPts.Length; ++index)
        screen[index] = new Point((int) physicalPts[index].X, (int) physicalPts[index].Y);
      return screen;
    }

    public PointF[] TranslatePointsToPhysical(Point[] screenPts)
    {
      PointF[] pts = new PointF[screenPts.Length];
      for (int index = 0; index < screenPts.Length; ++index)
        pts[index] = new PointF((float) screenPts[index].X, (float) screenPts[index].Y);
      this.ToPhysicalMatrix.TransformPoints(pts);
      return pts;
    }

    public Point TranslatePointToScreen(PointF physicalPoint)
    {
      PointF[] pts = new PointF[1]{ physicalPoint };
      this.ToScreenMatrix.TransformPoints(pts);
      return new Point((int) pts[0].X, (int) pts[0].Y);
    }

    public PointF TranslatePointToPhysical(Point screenPoint)
    {
      PointF[] pts = new PointF[1]
      {
        new PointF((float) screenPoint.X, (float) screenPoint.Y)
      };
      this.ToPhysicalMatrix.TransformPoints(pts);
      return pts[0];
    }

    public ArrayList TranslatePointsToScreen(ArrayList physicalPts)
    {
      ArrayList screen = new ArrayList();
      for (int index = 0; index < physicalPts.Count; ++index)
        screen.Add((object) this.TranslatePointToScreen((PointF) physicalPts[index]));
      return screen;
    }

    public ArrayList TranslatePointsToPhysical(ArrayList screenPts)
    {
      ArrayList physical = new ArrayList();
      for (int index = 0; index < screenPts.Count; ++index)
        physical.Add((object) this.TranslatePointToPhysical((Point) screenPts[index]));
      return physical;
    }

    public float TranslateXDeltaToPhysical(int XDelta)
    {
      Point screenPoint = new Point(0, 0);
      PointF physical = this.TranslatePointToPhysical(new Point(XDelta, 0));
      double x1 = (double) physical.X;
      physical = this.TranslatePointToPhysical(screenPoint);
      double x2 = (double) physical.X;
      return (float) (x1 - x2);
    }

    public int TranslateXDeltaToScreen(float XDelta)
    {
      PointF physicalPoint = new PointF(0.0f, 0.0f);
      Point screen = this.TranslatePointToScreen(new PointF(XDelta, 0.0f));
      int x1 = screen.X;
      screen = this.TranslatePointToScreen(physicalPoint);
      int x2 = screen.X;
      return x1 - x2;
    }

    public float TranslateYDeltaToPhysical(int YDelta)
    {
      Point screenPoint = new Point(0, 0);
      PointF physical = this.TranslatePointToPhysical(new Point(0, YDelta));
      double y1 = (double) physical.Y;
      physical = this.TranslatePointToPhysical(screenPoint);
      double y2 = (double) physical.Y;
      return (float) (y1 - y2);
    }

    public int TranslateYDeltaToScreen(float YDelta)
    {
      PointF physicalPoint = new PointF(0.0f, 0.0f);
      Point screen = this.TranslatePointToScreen(new PointF(0.0f, YDelta));
      int y1 = screen.Y;
      screen = this.TranslatePointToScreen(physicalPoint);
      int y2 = screen.Y;
      return y1 - y2;
    }

    public Size TranslateDeltaToScreen(SizeF Delta)
    {
      PointF physicalPoint1 = new PointF(0.0f, 0.0f);
      PointF physicalPoint2 = new PointF(Delta.Width, Delta.Height);
      Point screen = this.TranslatePointToScreen(physicalPoint2);
      int x1 = screen.X;
      screen = this.TranslatePointToScreen(physicalPoint1);
      int x2 = screen.X;
      int width = x1 - x2;
      screen = this.TranslatePointToScreen(physicalPoint2);
      int y1 = screen.Y;
      screen = this.TranslatePointToScreen(physicalPoint1);
      int y2 = screen.Y;
      int height = y1 - y2;
      return new Size(width, height);
    }

    public SizeF TranslateDeltaToPhysical(Size Delta)
    {
      Point screenPoint1 = new Point(0, 0);
      Point screenPoint2 = new Point(Delta.Width, Delta.Height);
      PointF physical = this.TranslatePointToPhysical(screenPoint2);
      double x1 = (double) physical.X;
      physical = this.TranslatePointToPhysical(screenPoint1);
      double x2 = (double) physical.X;
      double width = x1 - x2;
      physical = this.TranslatePointToPhysical(screenPoint2);
      double y1 = (double) physical.Y;
      physical = this.TranslatePointToPhysical(screenPoint1);
      double y2 = (double) physical.Y;
      double height = y1 - y2;
      return new SizeF((float) width, (float) height);
    }

    [Test]
    private void TestConstructors()
    {
      Matrix M = new Matrix(1f, 2f, 3f, 5f, 9f, 6f);
      ScreenMatrix screenMatrix1 = new ScreenMatrix(M);
      if (screenMatrix1.ToScreenMatrix != M)
        throw new Exception("Matrix Constructor for ScreenMatrix failed");
      if (screenMatrix1.AutoSize != ResizeAlgorithm.None)
        throw new Exception("Matrix contructor failed: Autosize default is None.");
      ScreenMatrix screenMatrix2 = new ScreenMatrix();
      if (!screenMatrix2.ToScreenMatrix.IsIdentity)
        throw new Exception("Default ScreenMatrix  Constructor failed");
      if (!screenMatrix2.ToPhysicalMatrix.IsIdentity)
        throw new Exception("Default ScreenMatrix  Constructor failed");
      if (screenMatrix2.AutoSize != ResizeAlgorithm.None)
        throw new Exception("Default ScreenMatrix Constructor failed: Autosize default is None.");
      Rectangle ScreenSize = new Rectangle(1, 2, 3, 4);
      RectangleF PhysicalSize = new RectangleF(1.1f, 2.1f, 3.1f, 4.1f);
      float PercentResize = 97.9f;
      ScreenMatrix screenMatrix3 = new ScreenMatrix(ScreenSize, PhysicalSize, PercentResize);
      if (!screenMatrix3.ToScreenMatrix.IsIdentity)
        throw new Exception("ScreenMatrix WorldSize Constructor Failed");
      if (!screenMatrix3.ToPhysicalMatrix.IsIdentity)
        throw new Exception("ScreenMatrix WorldSize Constructor Failed");
      if (screenMatrix3.AutoSize != ResizeAlgorithm.None)
        throw new Exception("ScreenMatrix WorldSize Constructor Failed: Autosize default is None.");
      if (screenMatrix3.PhysicalSize != PhysicalSize)
        throw new Exception("ScreenMatrix WorldSize Constructor Failed: Physical size not persisted");
      if (screenMatrix3.ScreenSize != ScreenSize)
        throw new Exception("ScreenMatrix ScreenSize Constructor Failed: Screen size not persisted");
    }

    [Test]
    private void TestAccessorProperies()
    {
      Matrix matrix1 = new Matrix(1f, 2f, 3f, 5f, 9f, 6f);
      Matrix matrix2 = new Matrix(1f, 2f, 3f, 5f, 4f, 3f);
      this.toScreenMatrix = matrix1;
      this.toPhysicalMatrix = matrix2;
      if (this.ToScreenMatrix != matrix1)
        throw new Exception("Accessor ToScreenMatrix Failed");
      if (this.ToPhysicalMatrix != matrix2)
        throw new Exception("Accessor ToPhysicalMatrix Failed");
      this.percentAutoSize = 80f;
      if ((double) this.PercentAutoSize != 80.0)
        throw new Exception("Accessor PercentAutoSize Failed");
      RectangleF rectangleF = new RectangleF(1.1f, 2.1f, 3.1f, 4.1f);
      Rectangle rectangle = new Rectangle(1, 2, 3, 4);
      this.physicalSize = rectangleF;
      if (this.PhysicalSize != rectangleF)
        throw new Exception("Accessor PhysicalSize Failed");
      this.screenSize = rectangle;
      if (this.ScreenSize != rectangle)
        throw new Exception("Accessor ScreenSize Failed");
      this.autoSize = ResizeAlgorithm.ResizeIndependently;
      if (this.AutoSize != ResizeAlgorithm.ResizeIndependently)
        throw new Exception("Accessor AutoSize Failed ");
    }

    private bool MatrixIsEqual(Matrix m, Matrix n)
    {
      int index = 0;
      foreach (int element in m.Elements)
      {
        if (element != (int) n.Elements[index])
          return false;
        ++index;
      }
      return true;
    }

    [Test]
    private void TestSetterProperies()
    {
      Matrix n1 = new Matrix(1f, 2f, 3f, 5f, 9f, 6f);
      Matrix n2 = n1.Clone();
      n2.Invert();
      this.ToScreenMatrix = n1;
      if (!this.MatrixIsEqual(this.toScreenMatrix, n1))
        throw new Exception("Accessor ToScreenMatrix Failed");
      if (!this.MatrixIsEqual(this.toPhysicalMatrix, n2))
        throw new Exception("Setter ToScreen Matrix failed -- inverse not set");
      this.AutoSize = ResizeAlgorithm.None;
      RectangleF rectangleF = new RectangleF(1.1f, 2.1f, 3.1f, 4.1f);
      Rectangle rectangle = new Rectangle(1, 2, 3, 4);
      this.PhysicalSize = rectangleF;
      if (this.physicalSize != rectangleF)
        throw new Exception("Setter PhysicalSize failed to set physicalSize");
      if (!this.MatrixIsEqual(this.toScreenMatrix, n1))
        throw new Exception("Setter Physical Size modified toScreenMatrix during resize none");
      this.ScreenSize = rectangle;
      if (this.screenSize != rectangle)
        throw new Exception("Setter Screen size failed to set screenSize");
      if (!this.MatrixIsEqual(this.toScreenMatrix, n1))
        throw new Exception("Setter Physical Size modified toScreenMatrix during resize none");
    }

    private string ShowMatrix(Matrix m)
    {
      string str = "";
      foreach (float element in m.Elements)
        str = str + element.ToString() + " ";
      return str;
    }

    [Test]
    private void TestResizeConstrained()
    {
      this.ToScreenMatrix = new Matrix();
      this.PhysicalSize = new RectangleF(0.0f, 0.0f, 100f, 100f);
      this.ScreenSize = new Rectangle(0, 0, 200, 300);
      this.AutoSize = ResizeAlgorithm.ResizeConstrained;
      Matrix matrix1 = new Matrix();
      matrix1.Translate(0.0f, 50f);
      matrix1.Scale(2f, 2f);
      if (this.MatrixIsEqual(this.ToScreenMatrix, new Matrix()))
        throw new Exception("Autosize Setter failed -- ToScreenMatrix was not resized");
      if (!this.MatrixIsEqual(this.ToScreenMatrix, matrix1))
        throw new Exception("Autosize Setter failed -- ToScreenMatrix is not valid " + this.ShowMatrix(this.ToScreenMatrix) + this.ShowMatrix(matrix1));
      this.PhysicalSize = new RectangleF(400f, 500f, 200f, 300f);
      Matrix matrix2 = new Matrix();
      matrix2.Translate(-400f, -500f);
      if (!this.MatrixIsEqual(this.ToScreenMatrix, matrix2))
        throw new Exception("Translate Origin Failed: ToScreenMatrix is not valid " + this.ShowMatrix(this.ToScreenMatrix) + this.ShowMatrix(matrix2));
      PointF pointF = this.PhysicalToScreenOffset;
      pointF = (double) pointF.X == -400.0 ? this.PhysicalToScreenOffset : throw new Exception("OffsetX Property not valid");
      if ((double) pointF.Y != -500.0)
        throw new Exception("OffsetY Property not valid");
      this.PhysicalSize = new RectangleF(400f, 500f, 100f, 100f);
      this.ScreenSize = new Rectangle(0, 0, 500, 700);
      Matrix matrix3 = new Matrix();
      matrix3.Translate(0.0f, 100f);
      matrix3.Scale(5f, 5f);
      matrix3.Translate(-400f, -500f);
      if (!this.MatrixIsEqual(this.ToScreenMatrix, matrix3))
        throw new Exception("Translate O,S,T failed: ToScreenMatrix is not valid " + this.ShowMatrix(this.ToScreenMatrix) + this.ShowMatrix(matrix3));
      this.PercentAutoSize = 110f;
      Matrix matrix4 = new Matrix();
      float num1 = 25f;
      float num2 = 25f;
      matrix4.Translate(-num1, -num2);
      matrix4.Translate(0.0f, 100f);
      matrix4.Scale((float) (5.0 * (double) this.PercentAutoSize / 100.0), (float) (5.0 * (double) this.PercentAutoSize / 100.0));
      matrix4.Translate(-400f, -500f);
      if (!this.MatrixIsEqual(this.ToScreenMatrix, matrix4))
        throw new Exception("PercentAutosize failed: ToScreenMatrix is not valid " + this.ShowMatrix(this.ToScreenMatrix) + this.ShowMatrix(matrix4));
    }

    [Test]
    private void TestResizeIndependently()
    {
      this.ToScreenMatrix = new Matrix();
      this.PhysicalSize = new RectangleF(0.0f, 0.0f, 100f, 100f);
      this.ScreenSize = new Rectangle(0, 0, 200, 300);
      this.AutoSize = ResizeAlgorithm.ResizeIndependently;
      Matrix matrix1 = new Matrix();
      matrix1.Scale(2f, 3f);
      if (!this.MatrixIsEqual(this.ToScreenMatrix, matrix1))
        throw new Exception("ResizeIndependent-Scale Failed:" + this.ShowMatrix(this.ToScreenMatrix) + this.ShowMatrix(matrix1));
      this.PhysicalSize = new RectangleF(400f, 500f, 200f, 300f);
      Matrix matrix2 = new Matrix();
      matrix2.Translate(-400f, -500f);
      if (!this.MatrixIsEqual(this.ToScreenMatrix, matrix2))
        throw new Exception("ResizeIndependent-Translate Failed:" + this.ShowMatrix(this.ToScreenMatrix) + this.ShowMatrix(matrix2));
      this.PhysicalSize = new RectangleF(400f, 500f, 100f, 100f);
      this.ScreenSize = new Rectangle(0, 0, 500, 700);
      Matrix matrix3 = new Matrix();
      matrix3.Scale(5f, 7f);
      matrix3.Translate(-400f, -500f);
      if (!this.MatrixIsEqual(this.ToScreenMatrix, matrix3))
        throw new Exception("ResizeIndependent-TOST Failed:" + this.ShowMatrix(this.ToScreenMatrix) + this.ShowMatrix(matrix3));
      if ((double) this.PhysicalToScreenScaleX != 5.0)
        throw new Exception("PhysicalToScreenScaleX invalid : " + this.PhysicalToScreenScaleX.ToString());
      if ((double) this.PhysicalToScreenScaleY != 7.0)
        throw new Exception("PhysicalToScreenScaleY invalid : " + this.PhysicalToScreenScaleY.ToString());
      this.PercentAutoSize = 90f;
      Matrix matrix4 = new Matrix();
      float num1 = -25f;
      float num2 = -35f;
      matrix4.Translate(-num1, -num2);
      matrix4.Scale((float) (5.0 * (double) this.PercentAutoSize / 100.0), (float) (7.0 * (double) this.PercentAutoSize / 100.0));
      matrix4.Translate(-400f, -500f);
      if (!this.MatrixIsEqual(this.ToScreenMatrix, matrix4))
        throw new Exception("ResizeIndependent-PercentAutosize failed: ToScreenMatrix is not valid " + this.ShowMatrix(this.ToScreenMatrix) + this.ShowMatrix(matrix4));
    }
  }
}
