

using BioFoundry.LiquidHandler;
using BiomekControlLib;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

namespace Beckman.BiomekISeries.Driver
{
  public class BiomekDriver : ISequenceDriver
  {
    private BiomekControl Control;
    private Action<string> TraceLog;
    private bool Running;
    private bool Error;
    private string ErrorText;
    private bool CompletedFlagForDuringRecovery;
    private IDialogRequest DialogRequest;
    private bool StopHasBeenRequested;

    public BiomekDriver(Action<string> traceLog) => this.TraceLog = traceLog;

        public void Connect(string workspaceFileLocation)
        {
            Exception exception = null;
            Application.Current.Dispatcher.Invoke(delegate ()
            {
                try
                {
                    this.Control = (BiomekControl)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("7B4B2816-7228-467C-8C0B-0FC13375924F")));
                    this.Log("Control created");
                    this.Control.AbortOnUnhandledError = false;
                    //new ComAwareEventInfo(typeof(IBiomekControlEvents_Event), "OnAbort").AddEventHandler(this.Control, new IBiomekControlEvents_OnAbortEventHandler(this, (UIntPtr)ldftn(Control_OnAbort)));
                    //new ComAwareEventInfo(typeof(IBiomekControlEvents_Event), "OnError").AddEventHandler(this.Control, new IBiomekControlEvents_OnErrorEventHandler(this, (UIntPtr)ldftn(Control_OnError)));
                    //new ComAwareEventInfo(typeof(IBiomekControlEvents_Event), "OnDialog").AddEventHandler(this.Control, new IBiomekControlEvents_OnDialogEventHandler(this, (UIntPtr)ldftn(Control_OnDialog)));
                    //new ComAwareEventInfo(typeof(IBiomekControlEvents_Event), "OnExecutionCompleted").AddEventHandler(this.Control, new IBiomekControlEvents_OnExecutionCompletedEventHandler(this, (UIntPtr)ldftn(Control_OnExecutionCompleted)));
                    if (!string.IsNullOrWhiteSpace(workspaceFileLocation))
                    {
                        this.Control.CurrentWorkspace.Open(workspaceFileLocation, Type.Missing);
                    }
                    else
                    {
                        this.Control.CurrentWorkspace.Open(Type.Missing, Type.Missing);
                    }
                    this.Log("Workspace opened");
                }
                catch (Exception exception)
                {
                    exception = exception;
                }
            });
            if (exception != null)
            {
                throw exception;
            }
        }

        private void Control_OnDialog(IDialogRequest dialog)
    {
      Thread.Sleep(1000);
      this.Log("Error event + " + dialog.Text);
      this.ErrorText = dialog.Text;
      this.Error = true;
      this.Running = false;
      this.DialogRequest = dialog;
    }

    private void Control_OnExecutionCompleted(bool success, string Message)
    {
      this.Log("Execution complete.");
      this.Running = false;
      this.CompletedFlagForDuringRecovery = true;
    }

    private void Control_OnError(IDialogRequest error)
    {
      this.CompletedFlagForDuringRecovery = false;
      Thread.Sleep(1000);
      this.Log("Error event + " + error.Text);
      this.ErrorText = error.Text;
      this.Error = true;
      this.Running = false;
      this.DialogRequest = error;
    }

    private void Control_OnAbort()
    {
      this.CompletedFlagForDuringRecovery = true;
      this.Log("Execution Aborted.");
      this.Error = true;
      if (string.IsNullOrEmpty(this.ErrorText))
        this.ErrorText = "Abort";
      this.Running = false;
    }

    public void Disconnect(string pathToExecutable)
    {
      this.Log(nameof (Disconnect));
      Exception exception = (Exception) null;
      Application.Current.Dispatcher.Invoke((Action) (() =>
      {
        try
        {
          if (this.Control != null)
          {
            try
            {
              // ISSUE: reference to a compiler-generated method
              this.Control.Abort();
              if (this.Control.CurrentWorkspace.Opened)
              {
                if (this.Control.CurrentMethod != null)
                {
                  this.Log("Closing Method");
                  // ISSUE: reference to a compiler-generated method
                  this.Control.CurrentMethod.Close();
                }
                this.Log("Closing Workspace");
                // ISSUE: reference to a compiler-generated method
                this.Control.CurrentWorkspace.Close();
              }
            }
            catch (Exception ex)
            {
              this.Log("Exception caught while closing Biomek workspace: " + ex.Message);
            }
            this.Log("Control Shutdown");
            // ISSUE: reference to a compiler-generated method
            this.Control.ShutDown();
            this.Control = (BiomekControl) null;
          }
          else
            this.Log("Control is null");
        }
        catch (Exception ex)
        {
          exception = ex;
          this.Log("Exception caught while closing Biomek workspace: " + ex.Message);
        }
        this.Control = (BiomekControl) null;
      }));
      if (exception != null)
        throw exception;
      if (string.IsNullOrEmpty(pathToExecutable))
        return;
      this.RestartRemoteClient(pathToExecutable);
    }

    public void RestartRemoteClient(string pathToExecutable)
    {
      if (string.IsNullOrEmpty(pathToExecutable))
        return;
      Process.Start(pathToExecutable);
    }

    public void Pause(bool isPaused)
    {
    }

    public void Stop()
    {
      this.StopHasBeenRequested = true;
      Application.Current.Dispatcher.BeginInvoke((Delegate) (() =>
      {
        if (this.Control == null || !this.Running)
          return;
        // ISSUE: reference to a compiler-generated method
        this.Control.Abort();
      }));
    }

    public void Log(string message)
    {
      if (this.TraceLog == null)
        return;
      this.TraceLog(message);
    }

    public bool IsMethodLoaded() => this.Control != null && this.Control.CurrentMethod != null;

    public void MoveProtocol(double timeoutInMin, string startingNest, string endingNest)
    {
      Exception exception = (Exception) null;
      this.LoadProtocol("MOVE", timeoutInMin);
      this.SetVariables(new Dictionary<string, string>()
      {
        {
          "SrcPosi",
          startingNest.Trim()
        },
        {
          "DstPosi",
          endingNest.Trim()
        }
      });
      this.RunProtocol(timeoutInMin);
      if (exception != null)
        throw exception;
      if (this.Error)
        throw new InvalidOperationException("Error during method execution: " + this.ErrorText);
    }

    public void LoadAndRunProtocol(string protocolName, double timeoutInMin)
    {
      this.LoadProtocol(protocolName, timeoutInMin);
      this.RunProtocol(timeoutInMin);
    }

    public void LoadProtocol(string protocolName, double timeoutInMin)
    {
      Exception exception = (Exception) null;
      Application.Current.Dispatcher.Invoke((Action) (() =>
      {
        try
        {
          this.Error = false;
          this.ErrorText = string.Empty;
          if (this.Control == null)
            throw new InvalidOperationException("Make sure instrument is connected before running a method.  Control == null.");
          this.Log("Load Method: " + (protocolName ?? "'Null'") + " - timeoutInMin: " + (object) timeoutInMin);
          if (this.Control.CurrentMethod == null)
            throw new InvalidOperationException("Control.CurrentMethod is null");
          // ISSUE: reference to a compiler-generated method
          this.Control.CurrentMethod.Open(protocolName);
        }
        catch (Exception ex)
        {
          exception = ex;
        }
      }));
      if (exception != null)
        throw exception;
      if (this.Error)
        throw new InvalidOperationException("Error during method execution: " + this.ErrorText);
    }

    public void RunProtocol(double timeoutInMin)
    {
      this.CompletedFlagForDuringRecovery = false;
      Exception exception = (Exception) null;
      DateTime timeout = DateTime.Now.AddMinutes(timeoutInMin);
      this.DialogRequest = (IDialogRequest) null;
      if (this.Control == null)
        throw new ArgumentException("Run Protocol: Control is null");
      Application.Current.Dispatcher.Invoke((Action) (() =>
      {
        try
        {
          this.DialogRequest = (IDialogRequest) null;
          this.Error = false;
          this.ErrorText = string.Empty;
          if (this.Control == null)
            throw new InvalidOperationException("Make sure instrument is connected before running a method.  Control == null.");
          this.Log("Run");
          this.Running = true;
          // ISSUE: reference to a compiler-generated method
          this.Control.Run((object) false);
        }
        catch (Exception ex)
        {
          exception = ex;
        }
      }));
      if (exception != null)
        throw exception;
      this.WaitForEndOfProtocol(timeout);
    }

    public void WaitForEndOfProtocol(DateTime timeout)
    {
      Thread.Sleep(5000);
      while (this.Running)
      {
        Thread.Sleep(1000);
        if (this.StopHasBeenRequested)
          return;
        if (DateTime.Now > timeout)
          throw new TimeoutException("Timeout waiting for Biomek method to complete");
        if (this.CompletedFlagForDuringRecovery)
        {
          this.CompletedFlagForDuringRecovery = false;
          return;
        }
      }
      if (this.Error)
      {
        // ISSUE: reference to a compiler-generated method
        this.DialogRequest.Display();
        throw new InvalidOperationException("Error during method execution: " + this.ErrorText);
      }
    }

    public void SetVariables(Dictionary<string, string> variableValueDictionary)
    {
      if (variableValueDictionary == null)
        throw new ArgumentException("Variables dictionary is null");
      if (this.Control == null)
        throw new ArgumentException("Control is null");
      if (this.Control.CurrentMethod == null)
        throw new ArgumentException("Current Method is null");
      Exception exception = (Exception) null;
      Application.Current.Dispatcher.Invoke((Action) (() =>
      {
        try
        {
          foreach (string key in variableValueDictionary.Keys)
          {
            string variableValue = variableValueDictionary[key];
            this.Log("Set Variable " + key + " = " + variableValue);
            // ISSUE: reference to a compiler-generated method
            this.Control.CurrentMethod.OverrideVariable(key, (object) variableValue);
          }
        }
        catch (Exception ex)
        {
          exception = ex;
        }
      }));
      if (exception != null)
        throw new InvalidOperationException("Error during Set Variables execution: " + exception.Message, exception);
    }

    public Dictionary<string, string> GetVariables(List<string> variablesToGet)
    {
      Dictionary<string, string> variables = new Dictionary<string, string>();
      Exception exception = (Exception) null;
      Application.Current.Dispatcher.Invoke((Action) (() =>
      {
        try
        {
          foreach (string str in variablesToGet)
            variables.Add(str, this.GetVariableValue(str));
        }
        catch (Exception ex)
        {
          exception = ex;
        }
      }));
      if (exception != null)
        throw new InvalidOperationException("Error during Get Variables execution: " + exception.Message, exception);
      return variables;
    }

        public string GetVariableValue(string variable)
        {
            string result = string.Empty;
            Exception exception = null;
            Application.Current.Dispatcher.Invoke(delegate ()
            {
                //try
                //{
                //    object variables = this.Control.CurrentMethod.GetVariables();
                //    if (BiomekDriver.<> o__27.<> p__2 == null)
                //    {
                //        BiomekDriver.<> o__27.<> p__2 = CallSite<Action<CallSite, BiomekDriver, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName | CSharpBinderFlags.ResultDiscarded, "Log", null, typeof(BiomekDriver), new CSharpArgumentInfo[]
                //        {
                //            CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
                //            CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
                //        }));
                //    }
                //    Action<CallSite, BiomekDriver, object> target = BiomekDriver.<> o__27.<> p__2.Target;
                //    CallSite<> p__ = BiomekDriver.<> o__27.<> p__2;
                //    BiomekDriver <> 4__this = this;
                //    if (BiomekDriver.<> o__27.<> p__1 == null)
                //    {
                //        BiomekDriver.<> o__27.<> p__1 = CallSite<Func<CallSite, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "ToString", null, typeof(BiomekDriver), new CSharpArgumentInfo[]
                //        {
                //            CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
                //        }));
                //    }
                //    Func<CallSite, object, object> target2 = BiomekDriver.<> o__27.<> p__1.Target;
                //    CallSite<> p__2 = BiomekDriver.<> o__27.<> p__1;
                //    if (BiomekDriver.<> o__27.<> p__0 == null)
                //    {
                //        BiomekDriver.<> o__27.<> p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(BiomekDriver), new CSharpArgumentInfo[]
                //        {
                //            CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                //            CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
                //        }));
                //    }
                //    target(<> p__, <> 4__this, target2(<> p__2, BiomekDriver.<> o__27.<> p__0.Target(BiomekDriver.<> o__27.<> p__0, variables, variable)));
                //    if (BiomekDriver.<> o__27.<> p__5 == null)
                //    {
                //        BiomekDriver.<> o__27.<> p__5 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(BiomekDriver)));
                //    }
                //    Func<CallSite, object, string> target3 = BiomekDriver.<> o__27.<> p__5.Target;
                //    CallSite<> p__3 = BiomekDriver.<> o__27.<> p__5;
                //    if (BiomekDriver.<> o__27.<> p__4 == null)
                //    {
                //        BiomekDriver.<> o__27.<> p__4 = CallSite<Func<CallSite, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "ToString", null, typeof(BiomekDriver), new CSharpArgumentInfo[]
                //        {
                //            CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
                //        }));
                //    }
                //    Func<CallSite, object, object> target4 = BiomekDriver.<> o__27.<> p__4.Target;
                //    CallSite<> p__4 = BiomekDriver.<> o__27.<> p__4;
                //    if (BiomekDriver.<> o__27.<> p__3 == null)
                //    {
                //        BiomekDriver.<> o__27.<> p__3 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(BiomekDriver), new CSharpArgumentInfo[]
                //        {
                //            CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                //            CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
                //        }));
                //    }
                //    result = target3(<> p__3, target4(<> p__4, BiomekDriver.<> o__27.<> p__3.Target(BiomekDriver.<> o__27.<> p__3, variables, variable)));
                //}
                //catch (Exception exception)
                //{
                //    exception = exception;
                //}
            });
            if (exception != null)
            {
                throw new InvalidOperationException("Error during Get Variable execution: " + exception.Message, exception);
            }
            return result;
        }

        public void ContinueOnProtocolError(double timeoutInMin)
    {
      this.Error = false;
      this.ErrorText = string.Empty;
      this.Running = true;
      this.WaitForEndOfProtocol(DateTime.Now.AddMinutes(timeoutInMin));
    }

    public void ShutDown() => this.Disconnect(string.Empty);
  }
}
