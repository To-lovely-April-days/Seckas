 
using System;

namespace Sagian.QueueEngine
{
  public interface IError
  {
    Exception Error { get; set; }

    bool Handled { get; set; }

    void Abort();

    void Retry();

    void Ignore();
  }
}
