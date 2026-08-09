
// Type: Sagian.Controls.ComboBoxItemEventArgs




using System;

namespace Sagian.Controls
{
  public class ComboBoxItemEventArgs : EventArgs
  {
    private ComboBoxItem _Item;

    public ComboBoxItemEventArgs(ComboBoxItem item) => this._Item = item;

    public ComboBoxItem Item => this._Item;
  }
}
