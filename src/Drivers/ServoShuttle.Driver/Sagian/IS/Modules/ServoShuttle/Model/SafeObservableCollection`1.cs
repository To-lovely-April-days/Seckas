

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Windows.Threading;

namespace Sagian.IS.Modules.ServoShuttle.Model
{
  public class SafeObservableCollection<T> : ObservableCollection<T>
  {
    private Dispatcher dispatcherUIThread;
    private Queue<SafeObservableCollection<T>.CollectionAction> pendingActions = new Queue<SafeObservableCollection<T>.CollectionAction>();
    private readonly object locker = new object();

    public SafeObservableCollection(Dispatcher dispatcher) => this.dispatcherUIThread = dispatcher;

    public SafeObservableCollection(Dispatcher dispatcher, IEnumerable<T> collection)
      : base(collection)
    {
      this.dispatcherUIThread = dispatcher;
    }

    protected override void SetItem(int index, T item)
    {
      if (this.dispatcherUIThread.CheckAccess())
      {
        base.SetItem(index, item);
      }
      else
      {
        lock (this.locker)
          this.pendingActions.Enqueue((SafeObservableCollection<T>.CollectionAction) new SafeObservableCollection<T>.SetAction()
          {
            Index = index,
            Item = item
          });
        this.dispatcherUIThread.BeginInvoke(DispatcherPriority.Background, (Delegate) new SafeObservableCollection<T>.ActionCallback(this.ProcessPendingActions));
      }
    }

    protected override void InsertItem(int index, T item)
    {
      if (this.dispatcherUIThread.CheckAccess())
      {
        base.InsertItem(index, item);
      }
      else
      {
        lock (this.locker)
          this.pendingActions.Enqueue((SafeObservableCollection<T>.CollectionAction) new SafeObservableCollection<T>.InsertAction()
          {
            Index = index,
            Item = item
          });
        this.dispatcherUIThread.BeginInvoke(DispatcherPriority.Background, (Delegate) new SafeObservableCollection<T>.ActionCallback(this.ProcessPendingActions));
      }
    }

    protected override void MoveItem(int oldIndex, int newIndex)
    {
      if (this.dispatcherUIThread.CheckAccess())
      {
        base.MoveItem(oldIndex, newIndex);
      }
      else
      {
        lock (this.locker)
          this.pendingActions.Enqueue((SafeObservableCollection<T>.CollectionAction) new SafeObservableCollection<T>.MoveAction()
          {
            OldIndex = oldIndex,
            NewIndex = newIndex
          });
        this.dispatcherUIThread.BeginInvoke(DispatcherPriority.Background, (Delegate) new SafeObservableCollection<T>.ActionCallback(this.ProcessPendingActions));
      }
    }

    protected override void ClearItems()
    {
      if (this.dispatcherUIThread.CheckAccess())
      {
        base.ClearItems();
      }
      else
      {
        lock (this.locker)
          this.pendingActions.Enqueue((SafeObservableCollection<T>.CollectionAction) new SafeObservableCollection<T>.ClearAction());
        this.dispatcherUIThread.BeginInvoke(DispatcherPriority.Send, (Delegate) new SafeObservableCollection<T>.ActionCallback(this.ProcessPendingActions));
      }
    }

    protected override void RemoveItem(int index)
    {
      if (this.dispatcherUIThread.CheckAccess())
      {
        base.RemoveItem(index);
      }
      else
      {
        lock (this.locker)
          this.pendingActions.Enqueue((SafeObservableCollection<T>.CollectionAction) new SafeObservableCollection<T>.RemoveAction()
          {
            Index = index
          });
        this.dispatcherUIThread.BeginInvoke(DispatcherPriority.Send, (Delegate) new SafeObservableCollection<T>.ActionCallback(this.ProcessPendingActions));
      }
    }

    protected void ProcessPendingActions()
    {
      Monitor.Enter(this.locker);
      try
      {
        while (this.pendingActions.Count > 0)
        {
          SafeObservableCollection<T>.CollectionAction collectionAction = this.pendingActions.Dequeue();
          Monitor.Exit(this.locker);
          switch (collectionAction)
          {
            case SafeObservableCollection<T>.SetAction _:
              SafeObservableCollection<T>.SetAction setAction = collectionAction as SafeObservableCollection<T>.SetAction;
              this.SetItem(setAction.Index, setAction.Item);
              break;
            case SafeObservableCollection<T>.InsertAction _:
              SafeObservableCollection<T>.InsertAction insertAction = collectionAction as SafeObservableCollection<T>.InsertAction;
              this.Insert(insertAction.Index, insertAction.Item);
              break;
            case SafeObservableCollection<T>.MoveAction _:
              SafeObservableCollection<T>.MoveAction moveAction = collectionAction as SafeObservableCollection<T>.MoveAction;
              this.MoveItem(moveAction.OldIndex, moveAction.NewIndex);
              break;
            case SafeObservableCollection<T>.ClearAction _:
              this.ClearItems();
              break;
            case SafeObservableCollection<T>.RemoveAction _:
              this.RemoveItem((collectionAction as SafeObservableCollection<T>.RemoveAction).Index);
              break;
          }
          Monitor.Enter(this.locker);
        }
      }
      catch (Exception ex)
      {
        throw;
      }
      finally
      {
        try
        {
          Monitor.Exit(this.locker);
        }
        catch (Exception ex)
        {
        }
      }
    }

    private delegate void ActionCallback();

    private enum ActionType
    {
      Set,
      Insert,
      Move,
      Clear,
      Remove,
    }

    private class CollectionAction
    {
      public SafeObservableCollection<T>.ActionType Action;
      private ObservableCollection<T> Collection;
    }

    private class SetAction : SafeObservableCollection<T>.CollectionAction
    {
      public int Index;
      public T Item;

      public SetAction() => this.Action = SafeObservableCollection<T>.ActionType.Set;
    }

    private class InsertAction : SafeObservableCollection<T>.CollectionAction
    {
      public int Index;
      public T Item;

      public InsertAction() => this.Action = SafeObservableCollection<T>.ActionType.Insert;
    }

    private class MoveAction : SafeObservableCollection<T>.CollectionAction
    {
      public int OldIndex;
      public int NewIndex;

      public MoveAction() => this.Action = SafeObservableCollection<T>.ActionType.Move;
    }

    private class ClearAction : SafeObservableCollection<T>.CollectionAction
    {
      public ClearAction() => this.Action = SafeObservableCollection<T>.ActionType.Clear;
    }

    private class RemoveAction : SafeObservableCollection<T>.CollectionAction
    {
      public int Index;

      public RemoveAction() => this.Action = SafeObservableCollection<T>.ActionType.Remove;
    }
  }
}
