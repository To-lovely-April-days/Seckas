 

namespace Sagian.QueueEngine
{
  public interface IExecutive
  {
    void LaunchAction(Action action);

    void AbortAction(Action action);
  }
}
