
// Type: Sagian.Controls.DialogButtonManager




using Sagian.TestingFramework;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class DialogButtonManager : Component, ISupportInitialize
  {
    private DialogButtonCollection _Buttons;
    private Point _Margins = new Point(8, 8);
    private StringAlignment _Alignment = StringAlignment.Center;
    private bool _UseDialogResult = true;
    private bool _Initializing = false;
    private Hashtable forms = new Hashtable();

    public DialogButtonManager(IContainer container)
    {
      container?.Add((IComponent) this);
      this._Buttons = new DialogButtonCollection(this);
    }

    public DialogButtonManager()
      : this((IContainer) null)
    {
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public DialogButtonCollection Buttons => this._Buttons;

    public Point Margins
    {
      get => this._Margins;
      set
      {
        if (!(value != this._Margins))
          return;
        this._Margins = value;
        this.PerformLayout();
      }
    }

    protected bool ShouldSerializeMargins() => this._Margins != new Point(8, 8);

    [DefaultValue(StringAlignment.Center)]
    public StringAlignment Alignment
    {
      get => this._Alignment;
      set
      {
        if (value == this._Alignment)
          return;
        this._Alignment = value;
        this.PerformLayout();
      }
    }

    [DefaultValue(true)]
    public bool UseDialogResult
    {
      get => this._UseDialogResult;
      set => this._UseDialogResult = value;
    }

    void ISupportInitialize.BeginInit() => this._Initializing = true;

    void ISupportInitialize.EndInit()
    {
      this._Initializing = false;
      foreach (DialogButton button in (CollectionBase) this.Buttons)
        this.AddButton(button.Button);
    }

    internal void AddButton(Button button)
    {
      if (this.DesignMode || this._Initializing || button == null || button.Parent == null)
        return;
      Control parent = button.Parent;
      ArrayList arrayList = (ArrayList) this.forms[(object) parent];
      if (arrayList == null)
      {
        arrayList = new ArrayList();
        this.forms[(object) parent] = (object) arrayList;
        parent.Layout += new LayoutEventHandler(this.LayoutButtons);
      }
      arrayList.Add((object) button);
    }

    internal void RemoveButton(Button button)
    {
      if (this.DesignMode || this._Initializing || button == null || button.Parent == null)
        return;
      Control parent = button.Parent;
      ArrayList form = (ArrayList) this.forms[(object) parent];
      if (form == null)
        return;
      form.Remove((object) button);
      if (form.Count != 0)
        return;
      parent.Layout -= new LayoutEventHandler(this.LayoutButtons);
      this.forms.Remove((object) parent);
    }

    public void PerformLayout()
    {
      foreach (object key in (IEnumerable) this.forms.Keys)
        this.LayoutButtons(key, (LayoutEventArgs) null);
    }

    private void LayoutButtons(object sender, LayoutEventArgs e)
    {
      ArrayList form = (ArrayList) this.forms[sender];
      DialogButtonManager.ButtonSorter.Default.UseDialogResult = this.UseDialogResult;
      form.Sort((IComparer) DialogButtonManager.ButtonSorter.Default);
      Control control = sender as Control;
      int x = this.Margins.X;
      int y = control.ClientSize.Height - 23 - this.Margins.Y;
      int num = -this.Margins.X;
      foreach (Button button in form)
      {
        num += button.Width + this.Margins.X;
        button.Height = 23;
      }
      switch (this.Alignment)
      {
        case StringAlignment.Center:
          x = (control.ClientSize.Width - num) / 2;
          break;
        case StringAlignment.Far:
          x = control.ClientSize.Width - num - this.Margins.X;
          break;
      }
      foreach (Button button in form)
      {
        button.Location = new Point(x, y);
        x += button.Width + this.Margins.X;
      }
    }

    private class ButtonSorter : IComparer
    {
      public static DialogButtonManager.ButtonSorter Default = new DialogButtonManager.ButtonSorter();
      public bool UseDialogResult = true;

      int IComparer.Compare(object obj1, object obj2)
      {
        Button button1 = (Button) obj1;
        Button button2 = (Button) obj2;
        if (!this.UseDialogResult)
          return button1.Left - button2.Left;
        int num = button1.DialogResult - button2.DialogResult;
        if (num == 0)
          return button1.Left - button2.Left;
        if (button2.DialogResult == DialogResult.Cancel)
          return -1;
        return button1.DialogResult == DialogResult.Cancel ? 1 : num;
      }
    }
  }
}
