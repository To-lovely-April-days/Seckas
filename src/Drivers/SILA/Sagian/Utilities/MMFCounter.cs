 
using Sagian.TestingFramework;
using System;
using System.Threading;

namespace Utilities
{
  [Owner("Chris Frolik")]
  public class MMFCounter : IDisposable
  {
    private MemoryMappedFile MMF;
    private MemoryMappedFileStream Data;
    private Mutex Mutex;

    public void Dispose()
    {
      this.Data.Close();
      this.MMF.Close();
      this.Mutex.Close();
    }

    public MMFCounter(string baseName)
    {
      this.MMF = new MemoryMappedFile((string) null, MapProtection.PageReadWrite, 4L, baseName + "_Map");
      this.Data = this.MMF.GetView(MapAccess.FileMapAllAccess, 0L, 4);
      this.Mutex = new Mutex(false, baseName + "_Mutex");
    }

    public void Inc()
    {
      this.Mutex.WaitOne();
      try
      {
        ++this.Value;
      }
      finally
      {
        this.Mutex.ReleaseMutex();
      }
    }

    public void Dec()
    {
      this.Mutex.WaitOne();
      try
      {
        --this.Value;
      }
      finally
      {
        this.Mutex.ReleaseMutex();
      }
    }

    public int Value
    {
      get
      {
        this.Mutex.WaitOne();
        try
        {
          return this.Data.ReadInt32(false);
        }
        finally
        {
          this.Mutex.ReleaseMutex();
        }
      }
      set
      {
        this.Mutex.WaitOne();
        try
        {
          this.Data.WriteInt32(false, value);
        }
        finally
        {
          this.Mutex.ReleaseMutex();
        }
      }
    }
  }
}
