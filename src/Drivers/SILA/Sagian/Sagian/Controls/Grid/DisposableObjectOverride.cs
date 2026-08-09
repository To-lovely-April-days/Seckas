
// Type: Sagian.Controls.Grid.DisposableObjectOverride




using System;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class DisposableObjectOverride : IDisposable
  {
    private IDisposable _Object;
    private bool _ShouldDispose;
    private bool _IsDisposed = false;

    public IDisposable Object
    {
      get => this._Object;
      set
      {
        if (this._Object == value)
          return;
        this.Dispose();
        this._Object = value;
        this._IsDisposed = false;
      }
    }

    public bool ShouldDispose
    {
      get => this._ShouldDispose;
      set => this._ShouldDispose = value;
    }

    public bool IsDisposed => this._IsDisposed;

    public DisposableObjectOverride(IDisposable obj, bool shouldDispose)
    {
      this._Object = obj;
      this._ShouldDispose = shouldDispose;
    }

    public DisposableObjectOverride NewRef() => new DisposableObjectOverride(this.Object, false);

    public void Dispose()
    {
      if (this.IsDisposed)
        return;
      if (this._ShouldDispose && this._Object != null)
      {
        this._Object.Dispose();
        this._Object = (IDisposable) null;
      }
      this._IsDisposed = true;
    }
  }
}
