using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public class Subject<T> : IObservable<T>, IObserver<T>
    {
        private List<IObserver<T>> Observers = new List<IObserver<T>>();

        public void OnCompleted()
        {
        }

        public void OnError(Exception error)
        {
            throw new NotImplementedException();
        }

        public void OnNext(T value)
        {
            IObserver<T>[] array = Observers.ToArray();
            for (int i = 0; i < array.Length; i++)
            {
                array[i].OnNext(value);
            }
        }

        public void SafeOnNext(T value)
        {
            List<Exception> list = null;
            IObserver<T>[] array = Observers.ToArray();
            foreach (IObserver<T> observer in array)
            {
                try
                {
                    observer.OnNext(value);
                }
                catch (Exception item)
                {
                    if (list == null)
                    {
                        list = new List<Exception>();
                    }

                    list.Add(item);
                }
            }

            if (list != null)
            {
                throw new AggregateException("Error publishing message, exceptions thrown by one or more subjects. See InnerExceptions for more detail.", list);
            }
        }

        public IDisposable Subscribe(IObserver<T> observer)
        {
            Observers.Add(observer);
            return new ObservableDispose(delegate
            {
                if (Observers.Contains(observer))
                {
                    Observers.Remove(observer);
                }
            });
        }

        public IDisposable Subscribe(Action<T> action)
        {
            Observer<T> observer = new Observer<T>(action);
            Observers.Add(observer);
            return new ObservableDispose(delegate
            {
                if (Observers.Contains(observer))
                {
                    Observers.Remove(observer);
                }
            });
        }
    }
}
