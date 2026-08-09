
// Type: Sagian.Controls.ValidationErrorManager




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ValidationErrorManager : Component
  {
    private Container components = (Container) null;
    private IUserInterfaceContext _CurrentContext = (IUserInterfaceContext) UIContext.Empty;
    private ValidationErrorCollection _Errors = new ValidationErrorCollection();
    private int UpdateCount = 0;
    private UIContextStack _ContextStack = new UIContextStack();
    private bool _IsRecreatingContext = false;

    public ValidationErrorManager(IContainer container)
    {
      container.Add((IComponent) this);
      this.InitializeComponent();
      this.HookEvents(this._Errors);
    }

    public ValidationErrorManager()
    {
      this.InitializeComponent();
      this.HookEvents(this._Errors);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = new Container();

    [Browsable(false)]
    public IUserInterfaceContext CurrentContext => this._CurrentContext;

    [Browsable(false)]
    public ValidationErrorCollection Errors
    {
      get => this._Errors;
      set
      {
        if (this._Errors == value)
          return;
        if (this._Errors != null)
          this.UnhookEvents(this._Errors);
        this._Errors = value;
        if (this._Errors != null)
          this.HookEvents(this._Errors);
        this.OnErrorCollectionChanged(EventArgs.Empty);
      }
    }

    [Browsable(false)]
    public bool IsUpdating => this.UpdateCount > 0;

    [Browsable(false)]
    protected UIContextStack ContextStack => this._ContextStack;

    public bool IsRecreatingContext => this._IsRecreatingContext;

    public void BeginUpdate()
    {
      if (this.UpdateCount == 0)
        this.OnUpdateStarted(EventArgs.Empty);
      ++this.UpdateCount;
    }

    public void EndUpdate()
    {
      --this.UpdateCount;
      if (this.UpdateCount != 0)
        return;
      this.OnUpdateFinished(EventArgs.Empty);
    }

    public void PushContext(IUserInterfaceContext ctx)
    {
      this.ContextStack.Push(ctx);
      this.SetCurrentContext(ctx);
    }

    public IUserInterfaceContext PopContext()
    {
      IUserInterfaceContext interfaceContext = this.ContextStack.Pop() ?? (IUserInterfaceContext) UIContext.Empty;
      this.SetCurrentContext(this.ContextStack.Top);
      return interfaceContext;
    }

    public void ClearContext()
    {
      this.ContextStack.Clear();
      this.SetCurrentContext((IUserInterfaceContext) UIContext.Empty);
    }

    public void RemoveContext(IUserInterfaceContext ctx) => this.ContextStack.Remove(ctx);

    public void ShowContext(ValidationError error)
    {
      this._IsRecreatingContext = true;
      try
      {
        this.ClearContext();
        foreach (IUserInterfaceContext context in error.ContextStack)
          this.RecreateContext(context);
        if (error.Context != null)
          this.RecreateContext(error.Context);
        error.OnShowContext();
      }
      finally
      {
        this._IsRecreatingContext = false;
      }
    }

    private void RecreateContext(IUserInterfaceContext ctx) => ctx.Recreate(this);

    public void RemoveErrorsForCurrentContext()
    {
      ArrayList arrayList = new ArrayList();
      foreach (ValidationError error in (CollectionBase) this.Errors)
      {
        if (error.ContextStack.Count >= this.ContextStack.Count)
        {
          bool flag = true;
          for (int index = 0; index < this.ContextStack.Count; ++index)
          {
            if (!this.ContextStack[index].Equals((object) error.ContextStack[index]))
              flag = false;
          }
          if (flag)
            arrayList.Add((object) error);
        }
      }
      foreach (ValidationError error in arrayList)
        this.Errors.Remove(error);
    }

    protected void SetCurrentContext(IUserInterfaceContext ctx)
    {
      this._CurrentContext = ctx;
      this.OnContextChanged(EventArgs.Empty);
    }

    public ContextCookie CreateContext(IUserInterfaceContext ctx) => new ContextCookie(this, ctx);

    public event ValidationErrorEventHandler ErrorAdded;

    public event ValidationErrorEventHandler ErrorRemoved;

    public event EventHandler ErrorsCleared;

    public event EventHandler ErrorCollectionChanged;

    public event EventHandler ContextChanged;

    public event EventHandler UpdateStarted;

    public event EventHandler UpdateFinished;

    protected virtual void OnErrorAdded(ValidationErrorEventArgs e)
    {
      e.Error.SetContextStack(this.ContextStack.ShallowCopy());
      if (this.ErrorAdded == null)
        return;
      this.ErrorAdded((object) this, e);
    }

    protected virtual void OnErrorRemoved(ValidationErrorEventArgs e)
    {
      if (this.ErrorRemoved == null)
        return;
      this.ErrorRemoved((object) this, e);
    }

    protected virtual void OnErrorCollectionChanged(EventArgs e)
    {
      if (this.ErrorCollectionChanged == null)
        return;
      this.ErrorCollectionChanged((object) this, e);
    }

    protected virtual void OnContextChanged(EventArgs e)
    {
      if (this.ContextChanged == null)
        return;
      this.ContextChanged((object) this, e);
    }

    protected virtual void OnErrorsCleared(EventArgs e)
    {
      if (this.ErrorsCleared == null)
        return;
      this.ErrorsCleared((object) this, e);
    }

    protected virtual void OnUpdateStarted(EventArgs e)
    {
      if (this.UpdateStarted == null)
        return;
      this.UpdateStarted((object) this, e);
    }

    protected virtual void OnUpdateFinished(EventArgs e)
    {
      if (this.UpdateFinished == null)
        return;
      this.UpdateFinished((object) this, e);
    }

    private void HookEvents(ValidationErrorCollection errors)
    {
      errors.ErrorAdded += new ValidationErrorEventHandler(this.OnErrorAdded);
      errors.ErrorRemoved += new ValidationErrorEventHandler(this.OnErrorRemoved);
      errors.ErrorsCleared += new EventHandler(this.OnErrorsCleared);
      errors.ErrorsClearing += new EventHandler(this.OnErrorsClearing);
      foreach (ValidationError error in (CollectionBase) errors)
        error.Fixed += new EventHandler(this.OnErrorFixed);
    }

    private void UnhookEvents(ValidationErrorCollection errors)
    {
      errors.ErrorAdded -= new ValidationErrorEventHandler(this.OnErrorAdded);
      errors.ErrorRemoved -= new ValidationErrorEventHandler(this.OnErrorRemoved);
      errors.ErrorsCleared -= new EventHandler(this.OnErrorsCleared);
      errors.ErrorsClearing -= new EventHandler(this.OnErrorsClearing);
    }

    private void OnErrorAdded(object sender, ValidationErrorEventArgs e)
    {
      e.Error.Fixed += new EventHandler(this.OnErrorFixed);
      this.OnErrorAdded(e);
    }

    private void OnErrorRemoved(object sender, ValidationErrorEventArgs e)
    {
      e.Error.Fixed -= new EventHandler(this.OnErrorFixed);
      this.OnErrorRemoved(e);
    }

    private void OnErrorsClearing(object sender, EventArgs e)
    {
      foreach (ValidationError error in (CollectionBase) this.Errors)
        error.Fixed -= new EventHandler(this.OnErrorFixed);
    }

    private void OnErrorsCleared(object sender, EventArgs e) => this.OnErrorsCleared(e);

    private void OnErrorFixed(object sender, EventArgs e) => this.Errors.Remove((ValidationError) sender);
  }
}
