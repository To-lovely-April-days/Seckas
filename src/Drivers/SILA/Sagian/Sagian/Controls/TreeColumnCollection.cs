
// Type: Sagian.Controls.TreeColumnCollection




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class TreeColumnCollection : CollectionBase
  {
    private TreeBase _Owner;

    public TreeColumnCollection(TreeBase owner) => this._Owner = owner != null ? owner : throw new ArgumentNullException(nameof (owner), "Owner cannot be null.");

    public TreeColumn this[int index]
    {
      get => (TreeColumn) this.InnerList[index];
      set => this.InnerList[index] = (object) value;
    }

    public int IndexOf(TreeColumn column) => this.InnerList.IndexOf((object) column);

    protected override void OnInsertComplete(int index, object value)
    {
      TreeColumn column = (TreeColumn) value;
      column.SetOwner(this);
      this.Invalidate(column);
      base.OnInsertComplete(index, value);
    }

    protected override void OnClearComplete() => this.Invalidate((TreeColumn) null);

    public int Add(TreeColumn column)
    {
      int num = this.InnerList.Add((object) column);
      column.SetOwner(this);
      return num;
    }

    public void AddRange(TreeColumn[] columns)
    {
      foreach (TreeColumn column in columns)
        this.Add(column);
    }

    public TreeColumn Add(string text)
    {
      TreeColumn treeColumn = new TreeColumn();
      treeColumn.SetOwner(this);
      treeColumn.Text = text;
      this.InnerList.Add((object) treeColumn);
      return treeColumn;
    }

    public void Invalidate(TreeColumn column)
    {
      if (this._Owner == null)
        return;
      this._Owner.Header.Invalidate(column);
    }

    internal void WidthChanged(TreeColumn column) => this._Owner.ColumnWidthChanged(column);

    internal void WidthChanging(TreeColumn column, ref int newWidth) => this._Owner.ColumnWidthChanging(column, ref newWidth);
  }
}
