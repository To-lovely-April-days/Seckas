
// Type: Sagian.Controls.ValidationError




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ValidationError
  {
    private string _Description;
    private ValidationErrorType _ErrorType;
    private IUserInterfaceContext _Context;
    private UIContextStack _ContextStack = new UIContextStack((IUserInterfaceContext) UIContext.Empty);

    public string Description => this._Description;

    public ValidationErrorType ErrorType => this._ErrorType;

    public IUserInterfaceContext Context
    {
      get => this._Context;
      set => this._Context = value;
    }

    public event EventHandler Fixed;

    public ValidationError(string description)
      : this(description, ValidationErrorType.Error, (IUserInterfaceContext) null)
    {
    }

    public ValidationError(string description, IUserInterfaceContext context)
      : this(description, ValidationErrorType.Error, context)
    {
    }

    public ValidationError(string description, ValidationErrorType type)
      : this(description, type, (IUserInterfaceContext) null)
    {
      this._Description = description;
      this._ErrorType = type;
    }

    public ValidationError(
      string description,
      ValidationErrorType type,
      IUserInterfaceContext context)
    {
      this._Description = description;
      this._ErrorType = type;
      this._Context = context;
    }

    public override string ToString() => this._Description;

    public void MakeFixed() => this.OnFixed(EventArgs.Empty);

    protected virtual void OnFixed(EventArgs e)
    {
      if (this.Fixed == null)
        return;
      this.Fixed((object) this, e);
    }

    public virtual void OnShowContext()
    {
    }

    public UIContextStack ContextStack => this._ContextStack;

    internal void SetContextStack(UIContextStack ctx) => this._ContextStack = ctx;
  }
}
