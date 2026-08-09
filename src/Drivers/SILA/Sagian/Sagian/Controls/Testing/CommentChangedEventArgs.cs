
// Type: Sagian.Controls.Testing.CommentChangedEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class CommentChangedEventArgs : EventArgs
  {
    private string _Comment;

    public string Comment => this._Comment;

    public CommentChangedEventArgs(string comment) => this._Comment = comment;
  }
}
