 

using Sagian.TestingFramework;
using System;
using System.IO;

namespace Sagian.IO
{
  [Tested(true)]
  [Owner("Jason Parkhurst")]
  public class TempFile : IDisposable
  {
    private const string Disposed_Text = "This TempFile object has been disposed.";
    private bool Disposed;
    private string _Name;

    public TempFile() => this._Name = Path.GetTempFileName();

    public TempFile(string tempFileName) => this._Name = tempFileName;

    ~TempFile() => this.Dispose(false);

    public string Name
    {
      get
      {
        if (this.Disposed)
          throw new ObjectDisposedException(nameof (TempFile), "This TempFile object has been disposed.");
        return this._Name;
      }
    }

    public void Dispose() => this.Dispose(true);

    private void Dispose(bool disposing)
    {
      if (this.Disposed)
        return;
      try
      {
        File.Delete(this._Name);
      }
      catch
      {
      }
      if (disposing)
        GC.SuppressFinalize((object) this);
      this.Disposed = true;
    }

    [TestOwner("JMP")]
    private class TempFileTests : TestSet
    {
      public void TestFinalizer()
      {
        string name = new TempFile().Name;
        TestSet.Assert(File.Exists(name));
        GC.Collect();
        GC.WaitForPendingFinalizers();
        TestSet.Assert(!File.Exists(name));
      }

      public void TestDispose()
      {
        string name;
        using (TempFile tempFile = new TempFile())
        {
          name = tempFile.Name;
          TestSet.Assert(File.Exists(name));
        }
        TestSet.Assert(!File.Exists(name));
        using (TempFile tempFile = new TempFile())
        {
          name = tempFile.Name;
          TestSet.Assert(File.Exists(name));
          File.Delete(name);
        }
        TestSet.Assert(!File.Exists(name));
      }

      [TestException("This TempFile object has been disposed.", ExceptionType = typeof (ObjectDisposedException))]
      public void TestDisposedCheck()
      {
        TempFile tempFile = new TempFile();
        File.Delete(tempFile.Name);
        tempFile.Dispose();
        string name = tempFile.Name;
      }

      public void TestSettableName()
      {
        string tempFileName = Path.GetTempFileName();
        using (TempFile tempFile = new TempFile(tempFileName))
          TestSet.Assert(tempFile.Name == tempFileName);
        TestSet.Assert(!File.Exists(tempFileName));
      }
    }
  }
}
