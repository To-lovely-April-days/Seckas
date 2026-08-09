
// Type: Sagian.Controls.AutoCompleteComboBox




using Sagian.TestingFramework;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class AutoCompleteComboBox : ComboBox
  {
    private bool UpdatingText = false;
    private bool UserUpdate = false;

    protected override void OnKeyDown(KeyEventArgs e)
    {
      this.UpdatingText = e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete;
      this.UserUpdate = true;
      base.OnKeyDown(e);
    }

    protected override void OnTextChanged(EventArgs e)
    {
      try
      {
        if (this.UpdatingText || !this.UserUpdate)
          return;
        this.UpdatingText = true;
        try
        {
          string text1 = this.Text;
          if (text1.Length <= 2)
            return;
          foreach (string text2 in this.Items)
          {
            if (text2.Length >= text1.Length && string.Compare(text2.Substring(0, text1.Length), text1, true) == 0)
            {
              int selectionStart = this.SelectionStart;
              AutoCompleteComboBox.SendMessage(this.Handle, 12, 0, text2);
              this.SelectionStart = selectionStart;
              this.SelectionLength = text2.Length - selectionStart + 1;
              break;
            }
          }
        }
        finally
        {
          this.UpdatingText = false;
        }
      }
      finally
      {
        this.UserUpdate = false;
        base.OnTextChanged(e);
      }
    }

    [DllImport("user32.dll")]
    private static extern int SendMessage(
      IntPtr hWndControl,
      int WM_SETTEXT,
      int wParam,
      [MarshalAs(UnmanagedType.LPStr)] string text);
  }
}
