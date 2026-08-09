
// Type: Sagian.Controls.FolderSelChangedEventArgs




using Sagian.TestingFramework;
using System;
using System.Text;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class FolderSelChangedEventArgs : EventArgs, IDisposable
  {
    private IntPtr pidlNewSelect;

    internal FolderSelChangedEventArgs(IntPtr pidlNewSelect) => this.pidlNewSelect = pidlNewSelect;

    public IntPtr CurSelFolderPidl => this.pidlNewSelect;

    public string CurSelFolderPath
    {
      get
      {
        StringBuilder pszPath = new StringBuilder(260);
        ShellFolderBrowser.UnManagedMethods.SHGetPathFromIDList(this.pidlNewSelect, pszPath);
        return pszPath.ToString();
      }
    }

    public void Dispose() => ShellFolderBrowser.UnManagedMethods.SHMemFree(this.pidlNewSelect);
  }
}
