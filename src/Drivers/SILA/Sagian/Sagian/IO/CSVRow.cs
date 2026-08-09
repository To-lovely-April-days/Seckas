 

using System;
using System.Collections;

namespace Sagian.IO
{
  [Sagian.TestingFramework.Owner("Chris Frolik")]
  [Serializable]
  public class CSVRow : CollectionBase
  {
    private CommaSeparatedValuesFile Owner;
    private int _NonEmptyCount = 0;

    internal void SetOwner(CommaSeparatedValuesFile file) => this.Owner = file;

    internal CSVRow(CommaSeparatedValuesFile owner) => this.Owner = owner;

    public CSVRow()
    {
    }

    public CSVRow(params string[] data)
    {
      foreach (object obj in data)
        this.List.Add(obj);
    }

    protected override void OnClearComplete() => this._NonEmptyCount = 0;

    protected override void OnInsertComplete(int index, object value)
    {
      if ((string) value != string.Empty)
        ++this._NonEmptyCount;
      base.OnInsertComplete(index, value);
      if (this.Owner == null)
        return;
      this.Owner.OnCellChanged(this, index);
    }

    protected override void OnSetComplete(int index, object oldValue, object newValue)
    {
      if ((string) oldValue == string.Empty && (string) newValue != string.Empty)
        ++this._NonEmptyCount;
      else if ((string) oldValue != string.Empty && (string) newValue == string.Empty)
        --this._NonEmptyCount;
      base.OnSetComplete(index, oldValue, newValue);
      if (this.Owner == null)
        return;
      this.Owner.OnCellChanged(this, index);
    }

    protected override void OnRemoveComplete(int index, object value)
    {
      if ((string) value != string.Empty)
        --this._NonEmptyCount;
      base.OnRemoveComplete(index, value);
      if (this.Owner == null)
        return;
      this.Owner.OnCellChanged(this, index);
    }

    public string this[int index]
    {
      get => index < 0 || index >= this.List.Count ? string.Empty : (string) this.List[index];
      set
      {
        while (index >= this.List.Count)
          this.List.Add((object) string.Empty);
        this.List[index] = (object) value;
      }
    }

    public int Add(string item) => this.List.Add((object) item);

    public int NonEmptyCount => this._NonEmptyCount;
  }
}
