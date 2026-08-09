
// Type: Sagian.Controls.Testing.GenericProgressForm




using Sagian.TestingFramework;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class GenericProgressForm : Form
  {
    private Label progress;
    private Panel pnlProgressBar;
    private ProgressBar progressBar;
    private Container components = (Container) null;
    private static GenericProgressForm _Global = (GenericProgressForm) null;

    public GenericProgressForm() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.progress = new Label();
      this.pnlProgressBar = new Panel();
      this.progressBar = new ProgressBar();
      this.pnlProgressBar.SuspendLayout();
      this.SuspendLayout();
      this.progress.Dock = DockStyle.Fill;
      this.progress.Location = new Point(0, 0);
      this.progress.Name = "progress";
      this.progress.Size = new Size(362, 70);
      this.progress.TabIndex = 0;
      this.progress.TextAlign = ContentAlignment.MiddleCenter;
      this.pnlProgressBar.Controls.Add((Control) this.progressBar);
      this.pnlProgressBar.Dock = DockStyle.Bottom;
      this.pnlProgressBar.Location = new Point(0, 70);
      this.pnlProgressBar.Name = "pnlProgressBar";
      this.pnlProgressBar.Size = new Size(362, 20);
      this.pnlProgressBar.TabIndex = 1;
      this.pnlProgressBar.Visible = false;
      this.progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.progressBar.Location = new Point(8, 5);
      this.progressBar.Name = "progressBar";
      this.progressBar.Size = new Size(344, 12);
      this.progressBar.TabIndex = 0;
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(362, 90);
      this.ControlBox = false;
      this.Controls.Add((Control) this.progress);
      this.Controls.Add((Control) this.pnlProgressBar);
      this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (GenericProgressForm);
      this.ShowInTaskbar = false;
      this.StartPosition = FormStartPosition.CenterScreen;
      this.Text = "Progress";
      this.TopMost = true;
      this.pnlProgressBar.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    public static GenericProgressForm Global
    {
      get
      {
        if (GenericProgressForm._Global == null || GenericProgressForm._Global.IsDisposed)
          GenericProgressForm._Global = new GenericProgressForm();
        return GenericProgressForm._Global;
      }
    }

    public void SetProgress(double percentage) => this.SetProgress((int) (percentage * 1000.0), 1000);

    public void SetProgress(int current, int max)
    {
      this.progressBar.Value = 0;
      this.progressBar.Maximum = max;
      this.progressBar.Minimum = 0;
      this.progressBar.Value = current;
      this.pnlProgressBar.Visible = true;
      this.Update();
    }

    public static void ShowProgress(string title, string text, params string[] args)
    {
      GenericProgressForm.Global.Text = title;
      GenericProgressForm.Global.progress.Text = string.Format(text, (object[]) args);
      GenericProgressForm.Global.Show();
      GenericProgressForm.Global.Update();
    }

    public static void HideProgress()
    {
      if (GenericProgressForm._Global == null)
        return;
      GenericProgressForm.Global.Hide();
      GenericProgressForm.Global.Dispose();
      GenericProgressForm._Global = (GenericProgressForm) null;
    }
  }
}
