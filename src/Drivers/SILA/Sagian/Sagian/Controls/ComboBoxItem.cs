
// Type: Sagian.Controls.ComboBoxItem




using Sagian.Text;
using System;

namespace Sagian.Controls
{
  public class ComboBoxItem : IComparable
  {
    private PowerComboBox _Owner;
    private string _Text;
    private object _Tag;
    private bool _Visible = true;

    internal ComboBoxItem(PowerComboBox owner, string text, object tag)
    {
      this._Owner = owner;
      this._Text = text;
      this._Tag = tag;
    }

    public PowerComboBox Owner => this._Owner;

    public string Text
    {
      get => this._Text;
      set
      {
        if (value == null)
          value = "";
        if (value == this._Text)
          return;
        this._Text = value;
        this._Owner.InvalidateItem(this);
      }
    }

    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    public bool Visible
    {
      get => this._Visible;
      set
      {
        if (value == this._Visible)
          return;
        this._Visible = value;
        this._Owner.ItemVisibleChanged(this);
      }
    }

    public int CompareTo(object obj)
    {
      ComboBoxItem comboBoxItem = obj as ComboBoxItem;
      if (obj == null)
        return -1;
      string lower = this._Owner.ActualText.ToLower();
      if (lower == this._Text)
        return -1;
      int num1 = this._Text.ToLower().IndexOf(lower) + 1;
      int num2 = comboBoxItem._Text.ToLower().IndexOf(lower) + 1;
      if (num1 == num2)
        return StringUtils.CompareLogicalStrings(this._Text, comboBoxItem._Text);
      if (num1 == 1)
        return -1;
      return num2 == 1 ? 1 : num1 - num2;
    }
  }
}
