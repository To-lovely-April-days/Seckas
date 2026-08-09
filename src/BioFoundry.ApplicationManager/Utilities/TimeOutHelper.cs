using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Telerik.Windows.Controls.MaskedInput.Tokens.Numeric;

namespace BioFoundry.ApplicationManager.Utilities
{
    /// <summary>
    /// 按照程序执行方式，分为A类： 同步执行。 B类主程序抛出新线程--线程内同步调用设备命令。 C类主程序抛出新线程--线程内手写driver-while判断超时
    /// </summary>
    public static class TimeOutHelper
    {
        //c类： 异步：while 条件内部判断复杂， 没必要只为了1个timeout的判断就再包一层。 
        public static bool IsTimeOut(DateTime timeout)
        {
            if (DateTime.Now > timeout)
            {
                return true; 
                //throw new TimeoutException("Timeout waiting for Test method to complete");
            }
            else
            {
                return false;
            }
        }


        public static bool IsTimeOut<T>(DateTime timeout, Action<T> act, T objParam)
        {
            if (DateTime.Now > timeout)
            {
                act(objParam);
                return true;
               
            }
            else
            { return false; }
        }
        /// <summary>
        /// 只要用这个方法包装的，就一定是会超时被干掉。  必须等待完成的不建议用这个。或者给极大值。
        /// </summary>
        /// <typeparam name="T1"></typeparam>
        /// <typeparam name="TReturn"></typeparam>
        /// <param name="func"></param>
        /// <param name="t"></param>
        /// <param name="IsAsync"></param>
        /// <param name="ms"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static TReturn ABTimeOut<T1, TReturn>(Func<object?, TReturn> func, T1 t, bool IsAsync = false, int ms = int.MaxValue
           )
        {
            TReturn returnVar;
            CancellationTokenSource cts = new CancellationTokenSource();

            var task = Task.Factory.StartNew<TReturn>(func, t, cts.Token);

            //超时不等
            int waitIndex = Task.WaitAny(new[] { task }, ms);

            if (waitIndex > -1)
            {//正常执行完成

                returnVar = task.Result;
            }
            else
            {
                //判断是超时就干掉。
                if (cts.Token.CanBeCanceled)
                {
                    cts.Cancel();
                }
                throw new Exception($"超时{func.GetMethodInfo().Name}");
            }
            return returnVar;
        }

    }
}
