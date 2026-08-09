
// Type: Sagian.Controls.ComboAutoCompleter




using Sagian.TestingFramework;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [ProvideProperty("AutomaticCompletion", typeof (ComboBox))]
  [Owner("Chris Frolik")]
  public class ComboAutoCompleter : Component, IExtenderProvider
  {
    private Container components = (Container) null;
    private bool _CaseSensitive = false;
    private bool _AutoCompleteOnMultipleMatches = false;
    private int _MinCharactersForAutoComplete = 1;
    private Hashtable HeldControls = new Hashtable();
    private ComboBox ActiveCombo;
    private string PreviousComboText = "";

    public ComboAutoCompleter(IContainer container)
    {
      container.Add((IComponent) this);
      this.InitializeComponent();
    }

    public ComboAutoCompleter() => this.InitializeComponent();

    private void InitializeComponent() => this.components = new Container();

    [DefaultValue(false)]
    public bool CaseSensitive
    {
      get => this._CaseSensitive;
      set => this._CaseSensitive = value;
    }

    [Description("If the typed text matches more than one entry, should we pick one and auto-complete?")]
    [DefaultValue(false)]
    public bool AutoCompleteOnMultipleMatches
    {
      get => this._AutoCompleteOnMultipleMatches;
      set => this._AutoCompleteOnMultipleMatches = value;
    }

    [Description("The text entered by the user must be at least this length before auto-completion will be performed.")]
    [DefaultValue(1)]
    public int MinCharactersForAutoComplete
    {
      get => this._MinCharactersForAutoComplete;
      set => this._MinCharactersForAutoComplete = value;
    }

    public bool CanExtend(object extendee) => extendee != null && extendee is ComboBox && ((ComboBox) extendee).DropDownStyle != ComboBoxStyle.DropDownList;

    public void SetAutomaticCompletion(Control control, bool value)
    {
      if (control == null)
        return;
      this.HeldControls[(object) control] = (object) value;
      if (value)
      {
        control.KeyDown += new KeyEventHandler(this.Combo_KeyDown);
        control.KeyUp += new KeyEventHandler(this.Combo_KeyUp);
      }
      else
      {
        control.KeyDown -= new KeyEventHandler(this.Combo_KeyDown);
        control.KeyUp -= new KeyEventHandler(this.Combo_KeyUp);
      }
    }

    [DefaultValue(false)]
    public bool GetAutomaticCompletion(Control control) => control != null && this.HeldControls.Contains((object) control) && (bool) this.HeldControls[(object) control];

    private void Combo_KeyDown(object sender, KeyEventArgs e)
    {
      this.ActiveCombo = (ComboBox) sender;
      this.PreviousComboText = this.ActiveCombo.Text;
    }

    private void Combo_KeyUp(object sender, KeyEventArgs e)
    {
      this.AutoCompleteCombo_KeyUp(sender as ComboBox, e);
      e.Handled = true;
    }

    public void AutoCompleteCombo_KeyUp(ComboBox cb, KeyEventArgs e)
    {
      if (this.ActiveCombo != cb || cb.Text == this.PreviousComboText)
        return;
      switch (e.KeyCode & Keys.KeyCode)
      {
        case Keys.Back:
          break;
        case Keys.Tab:
          break;
        case Keys.ShiftKey:
          break;
        case Keys.ControlKey:
          break;
        case Keys.Capital:
          break;
        case Keys.Left:
          break;
        case Keys.Up:
          break;
        case Keys.Right:
          break;
        case Keys.Down:
          break;
        case Keys.Delete:
          break;
        case Keys.Alt:
          break;
        default:
          string text = cb.Text;
          if (text.Length < this.MinCharactersForAutoComplete)
            break;
          int stringStartingWith = ComboAutoCompleter.FindStringStartingWith(cb, text, this.CaseSensitive, this.AutoCompleteOnMultipleMatches);
          if (stringStartingWith == -1)
            break;
          object obj = cb.Items[stringStartingWith];
          string str1 = cb.GetItemText(obj).Substring(text.Length);
          string str2 = text + str1;
          if (!(cb.Text != str2))
            break;
          cb.Text = str2;
          cb.SelectionStart = text.Length;
          cb.SelectionLength = str1.Length;
          break;
      }
    }

    public static int FindStringStartingWith(
      ComboBox cb,
      string text,
      bool caseSensitive,
      bool allowMultipleMatches)
    {
      return ComboAutoCompleter.FindStringStartingWith((IList) cb.Items, new ComboAutoCompleter.ObjectToStringFunction(((ListControl) cb).GetItemText), text, caseSensitive, allowMultipleMatches);
    }

    public static int FindStringStartingWith(
      IList items,
      ComboAutoCompleter.ObjectToStringFunction converter,
      string text,
      bool caseSensitive,
      bool allowMultipleMatches)
    {
      ArrayList arrayList = new ArrayList((ICollection) items);
      arrayList.Sort((IComparer) new ComboAutoCompleter.StringLengthComparer(converter));
      int stringStartingWith = -1;
      foreach (object obj in arrayList)
      {
        string str = converter(obj);
        if (str.Length >= text.Length && string.Compare(str.Substring(0, text.Length), text, !caseSensitive) == 0)
        {
          if (stringStartingWith != -1 && !allowMultipleMatches)
            return -1;
          stringStartingWith = items.IndexOf(obj);
          if (allowMultipleMatches)
            return stringStartingWith;
        }
      }
      return stringStartingWith;
    }

    public delegate string ObjectToStringFunction(object obj);

    private class StringLengthComparer : IComparer
    {
      private ComboAutoCompleter.ObjectToStringFunction Converter;

      public StringLengthComparer(
        ComboAutoCompleter.ObjectToStringFunction converter)
      {
        this.Converter = converter;
      }

      public int Compare(object x, object y) => this.Converter(x).Length.CompareTo((object) this.Converter(y).Length);
    }
  }
}
