using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace BioFoundry.ApplicationManager.Collections
{
    public class ThreadSafeObservableCollection<T> : ObservableCollection<T>
    {
        private Dispatcher _dispatcher;

        private ReaderWriterLockSlim _lock;

        public ThreadSafeObservableCollection()
        {
            _dispatcher = Dispatcher.CurrentDispatcher;
            _lock = new ReaderWriterLockSlim();
        }

        protected override void ClearItems()
        {
            _dispatcher.InvokeIfRequired(delegate
            {
                _lock.EnterWriteLock();
                try
                {
                    base.ClearItems();
                }
                finally
                {
                    _lock.ExitWriteLock();
                }
            }, DispatcherPriority.DataBind);
        }

        protected override void InsertItem(int index, T item)
        {
            _dispatcher.InvokeIfRequired(delegate
            {
                if (index <= base.Count)
                {
                    _lock.EnterWriteLock();
                    try
                    {
                        base.InsertItem(index, item);
                    }
                    finally
                    {
                        _lock.ExitWriteLock();
                    }
                }
            }, DispatcherPriority.DataBind);
        }

        protected override void MoveItem(int oldIndex, int newIndex)
        {
            _dispatcher.InvokeIfRequired(delegate
            {
                _lock.EnterReadLock();
                int count = base.Count;
                _lock.ExitReadLock();
                if (!(oldIndex >= count || newIndex >= count || oldIndex == newIndex))
                {
                    _lock.EnterWriteLock();
                    try
                    {
                        base.MoveItem(oldIndex, newIndex);
                    }
                    finally
                    {
                        _lock.ExitWriteLock();
                    }
                }
            }, DispatcherPriority.DataBind);
        }

        protected override void RemoveItem(int index)
        {
            _dispatcher.InvokeIfRequired(delegate
            {
                if (index < base.Count)
                {
                    _lock.EnterWriteLock();
                    try
                    {
                        base.RemoveItem(index);
                    }
                    finally
                    {
                        _lock.ExitWriteLock();
                    }
                }
            }, DispatcherPriority.DataBind);
        }

        protected override void SetItem(int index, T item)
        {
            _dispatcher.InvokeIfRequired(delegate
            {
                _lock.EnterWriteLock();
                try
                {
                    base.SetItem(index, item);
                }
                finally
                {
                    _lock.ExitWriteLock();
                }
            }, DispatcherPriority.DataBind);
        }

        public T[] ToSyncArray()
        {
            _lock.EnterReadLock();
            try
            {
                T[] array = new T[base.Count];
                CopyTo(array, 0);
                return array;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }
}
