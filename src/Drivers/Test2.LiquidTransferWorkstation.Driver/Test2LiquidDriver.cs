using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using BioFoundry.LiquidHandler;
using BioHandlerControl;
using BioHandlerControl.Modle;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.CSharp.RuntimeBinder;
using NPOI.OpenXmlFormats.Dml;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static LinqToDB.SqlQuery.SqlPredicate;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Test2.LiquidTransferWorkstation.Driver
{
    public enum LiquidDriver
    {
        Init,
        Run,
        Pause,
        Stop
    }

    public class Test2LiquidDriver : ISequenceDriver
    {
        /// <summary>
        /// 初始化BioHandlerRemoteControl类的新实例
        /// </summary>
        BioHandlerRemoteControl _bioHandlerRemoteControl;
        public BioHandlerRemoteControl BioHandlerRemoteControl { get => _bioHandlerRemoteControl; }

        private Action<string> TraceLog;

        private LiquidDriver liquidDriver = LiquidDriver.Stop;//属于我们整合软件的状态--一旦触发函数就改变--不用等设备返回真正的状态

        public void Log(string message)
        {
            if (this.TraceLog == null)
                return;
            this.TraceLog(message);
        }


        public Test2LiquidDriver(Action<string> traceLog) => this.TraceLog = traceLog;

        public void Connect()
        {
            try
            {
                if (null != _bioHandlerRemoteControl && _bioHandlerRemoteControl.GetConnectStatus())
                {
                    _bioHandlerRemoteControl.Shutdown();
                }

                _bioHandlerRemoteControl = null;
                this._bioHandlerRemoteControl = new BioHandlerRemoteControl(this.TraceLog);
                liquidDriver = LiquidDriver.Stop;
                var task = Task.Run(async () =>
                {
                    var connected = await _bioHandlerRemoteControl.ConnectAsync();
                    //_bioHandlerRemoteControl.Initialize();
                    this.Log("LiquidDriver " + connected);
                });
                Task.WaitAny(task);
                this.TraceLog("1");
                //socket通信必须放在ConnectAsync后面
                _bioHandlerRemoteControl.GetClearError();
                IsHave_LoadAndRunProtocol = false;
                is_lock_stop_timeout = false;
                Init();
                this.Log("Workspace opened");
            }
            catch (Exception exception)
            {
                string err = $"Exception caught while Connect  workspace:  {exception.Message}";
                this.Log(err);
                throw new InstrumentException(err);
            }
        }

        public void LoadProtocol(string protocolName, double timeoutInMin)
        {
            try
            {
                _bioHandlerRemoteControl.GetClearError();
                //_bioHandlerRemoteControl.Initialize();
                if (this.BioHandlerRemoteControl?.GetStatus()?.OpenCtsable ?? false)
                {
                    //param1 + param2
                    var result = this.BioHandlerRemoteControl.LoadProtocol(protocolName);
                    this.TraceLog($"LoadProtocol-{result}");
                    System.Threading.Thread.Sleep((int)timeoutInMin);

                }
                else
                {
                    this.TraceLog($"LoadProtocol-状态不是OpenCtsable");
                }

            }
            catch (Exception exception)
            {
                this.TraceLog($"LoadProtocol-Exception");
            }
        }

        public void RunProtocol(double timeoutInMin)
        {
            try
            {
                //param1 + param2 
                //Task.Factory.StartNew(delegate
                //    {

                var result2 = this.BioHandlerRemoteControl.RunProtocol();
                this.TraceLog($"RunProtocol-{result2}");

                if(timeoutInMin<1)
                {
                    throw new Exception("超时时间设置错误，必须大于或等于1,单位是分钟");
                }

                WaitForEndOfProtocol(DateTime.Now.AddMinutes(timeoutInMin));

                //}).ContinueWith(delegate (Task t)
                //{
                //    if (t.IsFaulted)
                //    {
                //        t.Exception.Handle((Exception e) => true);
                //    }
                //});

            }
            catch (Exception exception)
            {
                this.TraceLog($"RunProtocol-Exception");
            }
        }
        private bool Init()
        {
            liquidDriver = LiquidDriver.Init;
            bool init_res = false;
            init_res = TimeOutHelper.ABTimeOut<BioHandlerRemoteControl, bool>
               ((object o) =>
               { //执行init的开始 
                   this.TraceLog("2-Init");
                   return _bioHandlerRemoteControl.Initialize();
               },
               _bioHandlerRemoteControl, false, 120000
               );
            addTimes.Clear();

            if (init_res)
            {
                this.TraceLog("3-Init");
                init_res = TimeOutHelper.ABTimeOut<BioHandlerRemoteControl, bool>
                   ((object o) =>
                   { // 执行init的结束
                       while (true)
                       {
                           this.TraceLog("4-Init");
                           Thread.Sleep(1000);
                           var status = _bioHandlerRemoteControl.GetStatus();
                           this.TraceLog("5-Init");
                           if (status?.Error > 0)
                           {
                               this.TraceLog($"init-Error:{status.Error}");
                               throw new InstrumentException($"LiquidDriver Init Fail:{status.Error}");
                           }
                           if (status?.InitComplete ?? false)//InitComplete
                           {

                               return true;
                           }
                           this.TraceLog("6-Init");
                       }
                   },
                   _bioHandlerRemoteControl, false, 60000
                   );

            }
            else
            {
                this.TraceLog($"init-Exception");
                throw new InstrumentException("LiquidDriver Init Fail");
            }
            return init_res;
        }

        //是否执行过
        private bool IsHave_LoadAndRunProtocol = false;

        public void LoadAndRunProtocol(string protocolName, double timeoutInMin)
        {
            if (liquidDriver == LiquidDriver.Init || liquidDriver == LiquidDriver.Stop)
            {
                try
                {
                    liquidDriver = LiquidDriver.Run;

                    _bioHandlerRemoteControl.GetClearError();
                    //  this.TraceLog("7");

                    if (!IsHave_LoadAndRunProtocol)
                    {
                        if (this.BioHandlerRemoteControl?.GetStatus()?.OpenCtsable ?? false)
                        {
                            var result = this.BioHandlerRemoteControl.LoadProtocol(protocolName);
                            this.TraceLog($"LoadAndRunProtocol-LoadProtocol-{result}");
                            if (result)
                            {
                                IsHave_LoadAndRunProtocol = true;
                            }
                            else
                            { 
                                throw new InstrumentException("LoadAndRunProtocol-LoadProtocol- Fail");

                            }
                        }
                        else
                        {
                            this.TraceLog($"LoadAndRunProtocol-状态不是OpenCtsable");
                            throw new InstrumentException($"LoadAndRunProtocol-状态不是OpenCtsable");
                            
                        }


                    }
                    else
                    {
                        this.TraceLog($"LoadAndRunProtocol-状态已经加载过一次了");
                        
                    }

                    if (IsHave_LoadAndRunProtocol)
                    {
                        //     this.TraceLog("8");
                        //param1 + param2


                        // this.TraceLog("9");
                        //Task.Factory.StartNew(delegate(object remoteControl)
                        //{
                        System.Threading.Thread.Sleep((int)timeoutInMin);
                        //(remoteControl as BioHandlerRemoteControl)

                        //if (Init())
                        //{
                        //运行的开始
                        var result2 = this.BioHandlerRemoteControl.RunProtocol();
                        //运行的结束
                        this.TraceLog($"LoadAndRunProtocol-RunProtocol-{result2}");
                        if (result2)
                        {

                            WaitForEndOfProtocol(DateTime.Now.AddMinutes(timeoutInMin));
                            if (liquidDriver != LiquidDriver.Stop)
                            {
                                liquidDriver = LiquidDriver.Stop;//正常完成-没有异常---也有可能是上一次暂停导致的跳过到了stop
                                                                 //  this.TraceLog("10");
                            }

                        }
                        else
                        { 
                            throw new InstrumentException("LoadAndRunProtocol-RunProtocol- Fail");
                        }
                    }

                }
                catch (Exception exception)
                {
                    this.TraceLog($"LoadAndRunProtocol-Exception");
                    throw new InstrumentException($"LoadAndRunProtocol-Exception:{exception.Message}-{exception.StackTrace}");
                }
            }
        }
        public void SetVariables(Dictionary<string, string> variableValueDictionary)
        {
            //暂时 什么都不做
        }

        public Dictionary<string, string> GetVariables(List<string> variablesToGet)
        {
            //暂时 什么都不做
            return null;
        }

        public void ContinueOnProtocolError(double timeoutInMin)
        {
            this.TraceLog($"ContinueOnProtocolError:{this.BioHandlerRemoteControl.GetStatus().Error}");
        }

        private DateTime prevStopTime = DateTime.Now;
        public void Stop()
        {      //1秒内不允许重入
            if ((DateTime.Now - prevStopTime).TotalMilliseconds > 60)
            {
                prevStopTime = DateTime.Now;
            }
            else { return; }

            if (liquidDriver == LiquidDriver.Stop)
            {
                return;
            }

            liquidDriver = LiquidDriver.Stop;
            IsHave_LoadAndRunProtocol = false;
            if (null != _bioHandlerRemoteControl)
            {
                bool stop_res = false;
                stop_res = TimeOutHelper.ABTimeOut<BioHandlerRemoteControl, bool>
                   ((object o) =>
                   { //执行Stop
                       this.TraceLog("2-Stop");
                       return this.BioHandlerRemoteControl.Stop(); ;
                   },
                   _bioHandlerRemoteControl, false, 120000
                   );

                if (stop_res)
                {
                    this.TraceLog("3-Stop");
                    Thread.Sleep(3000);
                    stop_res = TimeOutHelper.ABTimeOut<BioHandlerRemoteControl, bool>
                      ((object o) =>
                      { // 执行init的结束

                          var status = _bioHandlerRemoteControl.GetStatus();
                          //必须running在前
                          while ((status?.Runing ?? false))
                          {
                              //||
                              //!(status?.Complete ?? false)
                              this.TraceLog("4-Stop");
                              Thread.Sleep(1000);
                              if (null != _bioHandlerRemoteControl)
                              {
                                  status = _bioHandlerRemoteControl.GetStatus();
                                  this.TraceLog("5-Stop");
                                  if (status?.Error > 0)
                                  {
                                      this.TraceLog($"Stop-Error:{status.Error}");
                                      return false;
                                  }
                                  this.TraceLog("6-Stop");
                              }
                              else { break; }
                          }
                          return true;
                      },
                      _bioHandlerRemoteControl, false, 180000
                      );
                }
                else
                {
                    this.TraceLog($"Stop-Exception");
                    throw new InstrumentException("LiquidDriver Stop Fail");
                }
            }
            addTimes.Clear();
        }

        public void ShutDown()
        {
            liquidDriver = LiquidDriver.Stop;
            addTimes.Clear();
            this.BioHandlerRemoteControl.Shutdown();
            _bioHandlerRemoteControl.GetClearError();
            //IsHave_LoadAndRunProtocol = false;
            Thread.Sleep(1000);
            if (!is_lock_stop_timeout) { this._bioHandlerRemoteControl = null; }


        }
        private DateTime prevPauseJoinInTime = DateTime.Now;
        private DateTime PauseBeginTime = DateTime.Now;
        public void Pause(bool isPaused)
        {
            //1秒内不允许重入
            if ((DateTime.Now - prevPauseJoinInTime).TotalMilliseconds > 60)
            {
                prevPauseJoinInTime = DateTime.Now;
            }
            else { return; }


            if (liquidDriver == LiquidDriver.Stop)
            {
                return;
            }

            if (null != _bioHandlerRemoteControl)
            {

                if (isPaused)
                {

                    if (liquidDriver == LiquidDriver.Pause)
                    {
                        return;
                    }


                    liquidDriver = LiquidDriver.Pause;


                    bool pause_res = false;
                    pause_res = TimeOutHelper.ABTimeOut<BioHandlerRemoteControl, bool>
                       ((object o) =>
                       { //执行pause 
                           this.TraceLog("2-pause");
                           PauseBeginTime = prevPauseJoinInTime;
                           return this.BioHandlerRemoteControl.Pause();
                       },
                       _bioHandlerRemoteControl, false, 120000
                       );

                    if (pause_res)
                    {
                        this.TraceLog("3-pause");
                    }
                    else
                    {
                        this.TraceLog($"pause-Exception");
                        throw new InstrumentException("LiquidDriver pause Fail");
                    }
                    //等待status里面的held--代表真正的机器暂停完成了；

                }
                else
                {

                    if (liquidDriver == LiquidDriver.Run)
                    {
                        return;
                    }

                    liquidDriver = LiquidDriver.Run;

                    //if (this.BioHandlerRemoteControl.GetStatus()?.Pauseable ?? false)
                    //{
                    //累加多次
                    addTimes.Add((prevPauseJoinInTime - PauseBeginTime).TotalMinutes);

                    if (this.BioHandlerRemoteControl?.Continue() ?? false)
                    { }
                    else
                    {
                        this.TraceLog($"Continue-Exception");
                        throw new InstrumentException("LiquidDriver Continue Fail");
                    }
                    //}
                }

            }


        }

        private ConcurrentBag<double> addTimes { get; set; } = new ConcurrentBag<double>();
        private object lock_stop_timeout = new object();
        private bool is_lock_stop_timeout = false;

        public void WaitForEndOfProtocol(DateTime timeout)
        {
            if (liquidDriver == LiquidDriver.Run)
            {
                Thread.Sleep(5000);

                //等状态和等超时应该是并行的， 符合任何1个就结束掉。
                List<Task> tasks = new List<Task>();

                RunModel runModel = new RunModel(this, timeout);

                //task1
                var taskTimeOut1 = Task.Factory.StartNew<bool>((ParamModel) =>
                {
                    //等超时 
                    var itemModel = (RunModel)ParamModel;

                    DateTime itemTimeout = itemModel.SettingTimeout;

                    while (true)
                    {
                        if (runModel.Cts.Token.IsCancellationRequested)
                        {
                            break;
                        }
                        Thread.Sleep(1000);
                        if (itemModel.Driver.liquidDriver == LiquidDriver.Stop) { break; }

                        if (liquidDriver == LiquidDriver.Pause)
                        {
                            continue;
                        }

                        if (itemModel.Driver.addTimes?.Count > 0)
                        {
                            itemTimeout = itemTimeout.AddMinutes(addTimes.Sum());
                        }


                        if (DateTime.Now > itemTimeout)
                        {
                            if (itemModel.Driver.liquidDriver == LiquidDriver.Stop)
                                break;

                            lock (lock_stop_timeout)
                            {
                                is_lock_stop_timeout = true;
                                try
                                {//为防止机械臂撞上去--必须停止并复位-回到起始位置。

                                    itemModel.Driver.Stop();

                                    //为防止机械臂撞上去--必须停止并复位-回到起始位置。

                                    itemModel.Driver.BioHandlerRemoteControl?.Home(); // xyz回归
                                }
                                catch (Exception ex)
                                {
                                    itemModel.Driver.TraceLog($"超时后、处理stop时异常{ex.Message}-{ex.StackTrace}");

                                }
                            }

                            return true;
                        }
                    }
                    return false;

                }, runModel, runModel.Cts.Token);
                tasks.Add(taskTimeOut1);


                var taskStatus2 = Task.Factory.StartNew<ValueTuple<bool, string>>((ParamModel) =>
                {
                    ValueTuple<bool, string> returnTuple = new ValueTuple<bool, string>() { Item1 = false, Item2 = string.Empty };
                    var itemModel = (RunModel)ParamModel;
                    //等状态
                    BioHandlerControl.Modle.Status status = null;

                    int i = 0;
                statusloop:
                    try
                    {
                        if (itemModel.Driver.liquidDriver == LiquidDriver.Stop)
                        {
                            //跳出
                        }
                        else
                        {
                            if (i > 3)
                            {
                                //跳出
                                //  itemModel.Driver.TraceLog("12");
                            }
                            else
                            {
                                status = itemModel.Driver.BioHandlerRemoteControl.GetStatus();
                                if (null == status)
                                {
                                    itemModel.Driver.TraceLog($"BioHandlerRemoteControl.GetStatus()为空");
                                }
                                //itemModel.Driver.TraceLog("13");
                                //运行中
                                while ((status?.Runing ?? false))
                                {
                                    if (liquidDriver == LiquidDriver.Pause)
                                    {
                                        continue;
                                    }
                                    if (is_lock_stop_timeout) { continue; }
                                    if (runModel.Cts.Token.IsCancellationRequested)
                                    {
                                        break;
                                    }
                                    Thread.Sleep(1000);
                                    lock (lock_stop_timeout)
                                    {
                                        if (!is_lock_stop_timeout && itemModel.Driver.liquidDriver == LiquidDriver.Stop)
                                        {
                                            break;
                                        }

                                        //Held:暂停完成 --Complete:运行完成
                                        status = itemModel.Driver.BioHandlerRemoteControl.GetStatus();
                                        //(status?.Held ?? false) ||
                                        if (status?.Complete ?? false || (!is_lock_stop_timeout && itemModel.Driver.liquidDriver == LiquidDriver.Stop))
                                            break;
                                        // itemModel.Driver.TraceLog("14"); 
                                    }

                                }
                                //跳出
                            }
                        }
                    }
                    catch (Exception exp)
                    {
                        itemModel.Driver.TraceLog($"{exp.Message}-{exp.StackTrace}");
                        // this.TraceLog("15");
                        i++;
                        goto statusloop;
                    }

                    if (i > 3 || status?.Error > 0)
                    {
                        returnTuple.Item1 = true;//有异常
                        returnTuple.Item2 = "Error during method execution: " + status?.Error;
                    }

                    return returnTuple;

                }, runModel, runModel.Cts.Token);

                tasks.Add(taskStatus2);
                //任何一个完成
                Task.WaitAny(tasks.ToArray());
                runModel.Cts.Cancel();
                is_lock_stop_timeout = false;
                if (taskStatus2.IsCompletedSuccessfully)
                {
                    var tupResult = taskStatus2.Result;
                    if (tupResult.Item1)
                    { //有异常 
                        throw new TimeoutException(tupResult.Item2);
                    }
                }
                else
                { 
                    var tupResult = taskTimeOut1?.Result??false;
                    if (tupResult)
                    {  //只有超时、才会抛出异常
                        throw new TimeoutException("Timeout waiting for Test method to complete");
                    } 

                }

            }
        }
    }

    public class RunModel
    {
        public RunModel(Test2LiquidDriver driver, DateTime settingTimeout)
        {
            Driver = driver;
            SettingTimeout = settingTimeout;
            Cts = new CancellationTokenSource();
        }

        public CancellationTokenSource Cts { get; private set; }
        public Test2LiquidDriver Driver { get; private set; }

        public DateTime SettingTimeout { get; private set; }

    }
}
