using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class TaskEx
    {
        private static readonly Task _sPreCompletedTask = GetCompletedTask();

        private static readonly Task _sPreCanceledTask = GetPreCanceledTask();

        public static Task Delay(int dueTimeMs, CancellationToken cancellationToken)
        {
            if (dueTimeMs < -1)
            {
                throw new ArgumentOutOfRangeException("dueTimeMs", "Invalid due time");
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return _sPreCanceledTask;
            }

            if (dueTimeMs == 0)
            {
                return _sPreCompletedTask;
            }

            TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
            CancellationTokenRegistration ctr = default(CancellationTokenRegistration);
            Timer timer = new Timer(delegate (object self)
            {
                ctr.Dispose();
                ((Timer)self).Dispose();
                tcs.TrySetResult(null);
            });
            if (cancellationToken.CanBeCanceled)
            {
                ctr = cancellationToken.Register(delegate
                {
                    timer.Dispose();
                    tcs.TrySetCanceled();
                });
            }

            timer.Change(dueTimeMs, -1);
            return tcs.Task;
        }

        private static Task GetPreCanceledTask()
        {
            TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
            taskCompletionSource.TrySetCanceled();
            return taskCompletionSource.Task;
        }

        private static Task GetCompletedTask()
        {
            TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
            taskCompletionSource.TrySetResult(null);
            return taskCompletionSource.Task;
        }
    }
}
