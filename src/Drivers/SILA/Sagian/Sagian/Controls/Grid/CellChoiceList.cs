
// Type: Sagian.Controls.Grid.CellChoiceList




using System.Collections.Specialized;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  [Editor("System.Windows.Forms.Design.StringCollectionEditor,System.Design", "System.Drawing.Design.UITypeEditor, System.Drawing")]
  public class CellChoiceList : StringCollection
  {
    private bool _CaseSensitive = false;

    public CellChoiceList()
    {
    }

    public CellChoiceList(params string[] values) => this.AddRange(values);

    public bool CaseSensitive
    {
      get => this._CaseSensitive;
      set => this._CaseSensitive = value;
    }

    public int IndexOf(string s, bool caseSensitive)
    {
      for (int index = 0; index < this.Count; ++index)
      {
        if (string.Compare(this[index], s, !caseSensitive) == 0)
          return index;
      }
      return -1;
    }

    public new int IndexOf(string s) => this.IndexOf(s, this.CaseSensitive);

    public new bool Contains(string s) => this.IndexOf(s) >= 0;

    public bool Contains(string s, bool caseSensitive) => this.IndexOf(s, caseSensitive) >= 0;
  }
}
