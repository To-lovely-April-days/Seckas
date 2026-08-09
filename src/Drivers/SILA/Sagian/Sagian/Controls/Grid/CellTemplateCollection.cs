
// Type: Sagian.Controls.Grid.CellTemplateCollection




using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  public class CellTemplateCollection : CollectionBase
  {
    private GridBase Owner;
    private bool _AllowDuplicateNames = true;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool AllowDuplicateNames
    {
      get => this._AllowDuplicateNames;
      set => this._AllowDuplicateNames = value;
    }

    public CellTemplate this[int index]
    {
      get => index >= this.Count ? (CellTemplate) null : (CellTemplate) this.List[index];
      set
      {
        this.EnsureCount(index + 1);
        this.List[index] = (object) value;
      }
    }

    public CellTemplate this[string name]
    {
      get
      {
        int index = this.IndexOf(name);
        return index < 0 ? (CellTemplate) null : this[index];
      }
    }

    public int IndexOf(string name)
    {
      for (int index = 0; index < this.Count; ++index)
      {
        if (this[index] != null && string.Compare(name, this[index].Name, true) == 0)
          return index;
      }
      return -1;
    }

    public bool Contains(string name) => this.IndexOf(name) >= 0;

    public int Add(CellTemplate template)
    {
      if (!this.AllowDuplicateNames)
      {
        int index = this.IndexOf(template.Name);
        if (index >= 0)
        {
          template.PropertyAssigner = this[index].PropertyAssigner;
          template.TextAssigner = this[index].TextAssigner;
          this.List.RemoveAt(index);
        }
      }
      return this.List.Add((object) template);
    }

    public void Remove(CellTemplate template) => this.List.Remove((object) template);

    public void EnsureCount(int count)
    {
      while (this.Count < count)
        this.Add((CellTemplate) null);
    }

    protected override void OnValidate(object value)
    {
      if (value == null)
        return;
      base.OnValidate(value);
    }

    protected override void OnInsertComplete(int index, object value)
    {
      base.OnInsertComplete(index, value);
      if (value == null)
        return;
      this.HookEvents((CellTemplate) value);
      this.SetOwner((CellTemplate) value);
    }

    protected override void OnSetComplete(int index, object oldValue, object newValue)
    {
      base.OnSetComplete(index, oldValue, newValue);
      if (newValue != null)
      {
        this.HookEvents((CellTemplate) newValue);
        this.SetOwner((CellTemplate) newValue);
      }
      if (oldValue == null)
        return;
      this.UnhookEvents((CellTemplate) oldValue);
    }

    protected override void OnRemoveComplete(int index, object value)
    {
      base.OnRemoveComplete(index, value);
      if (value == null)
        return;
      this.UnhookEvents((CellTemplate) value);
    }

    private void HookEvents(CellTemplate template) => template.RendererChanged += new EventHandler(this.template_RendererChanged);

    private void UnhookEvents(CellTemplate template) => template.RendererChanged -= new EventHandler(this.template_RendererChanged);

    private void SetOwner(CellTemplate value)
    {
      if (this.Owner == null || value.Renderer == null)
        return;
      value.Renderer.SetOwner(this.Owner);
    }

    internal void SetOwner(GridBase owner)
    {
      this.Owner = owner;
      for (int index = 0; index < this.Count; ++index)
      {
        if (this[index] != null)
          this.SetOwner(this[index]);
      }
    }

    private void template_RendererChanged(object sender, EventArgs e)
    {
      if (!(sender is CellTemplate))
        return;
      this.SetOwner((CellTemplate) sender);
    }
  }
}
