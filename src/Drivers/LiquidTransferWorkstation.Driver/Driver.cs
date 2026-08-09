using BioHandlerControl;
using BioHandlerControl.Modle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiquidTransferWorkstation.Driver
{
    public class Driver : ISequenceDriver
    {
        //BioHandlerRemoteControl bioHandlerRemoteControl=new BioHandlerRemoteControl();

        //private Action<string> TraceLog;

        //public void ContinueOnProtocolError(double timeoutInMin)
        //{

        //}

        //public Dictionary<string, string> GetVariables(List<string> variablesToGet)
        //{
        //    throw new NotImplementedException();
        //}

        //public void LoadAndRunProtocol(string protocolName, double timeoutInMin)
        //{
        //    try
        //    {
        //        if (this.bioHandlerRemoteControl?.GetStatus()?.OpenCtsable ?? false)
        //        {
        //            //param1 + param2
        //            var result = this.bioHandlerRemoteControl.LoadProtocol(protocolName);
        //            this.TraceLog($"LoadAndRunProtocol-LoadProtocol-{result}");
        //            System.Threading.Thread.Sleep((int)timeoutInMin);
        //            var result2 = this.bioHandlerRemoteControl.RunProtocol();
        //            this.TraceLog($"LoadAndRunProtocol-RunProtocol-{result2}");
        //            System.Threading.Thread.Sleep((int)timeoutInMin);
        //        }
        //        else
        //        {
        //            this.TraceLog($"LoadAndRunProtocol-状态不是OpenCtsable");
        //        }
        //    }
        //    catch (Exception exception)
        //    {
        //        this.TraceLog($"LoadAndRunProtocol-Exception");
        //    }
        //}

        //public void LoadProtocol(string protocolName, double timeoutInMin)
        //{
        //    try
        //    {
        //        if (this.bioHandlerRemoteControl?.GetStatus()?.OpenCtsable ?? false)
        //        {
        //            //param1 + param2
        //            var result = this.bioHandlerRemoteControl.LoadProtocol(protocolName);
        //            this.TraceLog($"LoadProtocol-{result}");
        //        }
        //        else
        //        {
        //            this.TraceLog($"LoadProtocol-状态不是OpenCtsable");
        //        }
        //        System.Threading.Thread.Sleep((int)timeoutInMin);
        //    }
        //    catch (Exception exception)
        //    {
        //        this.TraceLog($"LoadProtocol-Exception");
        //    }
        //}

        //public void RunProtocol(double timeoutInMin)
        //{
        //    try
        //    {
        //        var result = this.bioHandlerRemoteControl.RunProtocol();
        //        this.TraceLog($"RunProtocol-{result}");
        //        System.Threading.Thread.Sleep((int)timeoutInMin);
        //    }
        //    catch (Exception exception)
        //    {
        //        this.TraceLog($"RunProtocol-Exception");
        //    }
        //}

        //public void SetVariables(Dictionary<string, string> variableValueDictionary)
        //{
        //    //var result = bioHandlerRemoteControl.GetVariables();
        //}

        //public void ShutDown()
        //{
        //    this.bioHandlerRemoteControl.Shutdown();
        //}

        //public void Stop()
        //{
        //    this.bioHandlerRemoteControl.Stop();
        //}

        BioHandlerRemoteControl bioHandlerRemoteControl = new BioHandlerRemoteControl();

        private Action<string> TraceLog;

        public void Continue()
        {
            if (bioHandlerRemoteControl.GetStatus().Holding)
            {
                bioHandlerRemoteControl.Continue();
            }
        }

        public List<Variable> GetVariables()
        {
            return bioHandlerRemoteControl.GetVariables();
        }

        public void Initialize()
        {
            throw new NotImplementedException();
        }

        public bool LoadProtocol(string protocolName, double timeoutInMin)
        {
            try
            {
                if (this.bioHandlerRemoteControl?.GetStatus()?.OpenCtsable ?? false)
                {
                    //param1 + param2
                    var result = this.bioHandlerRemoteControl.LoadProtocol(protocolName);
                    this.TraceLog($"LoadProtocol-{result}");
                }
                else
                {
                    this.TraceLog($"LoadProtocol-状态不是OpenCtsable");
                }
                System.Threading.Thread.Sleep((int)timeoutInMin);
                return true;
            }
            catch (Exception exception)
            {
                this.TraceLog($"LoadProtocol-Exception");
            }
            return false;
        }

        public void Pause()
        {
            if (bioHandlerRemoteControl.GetStatus().Runing)
            {
                bioHandlerRemoteControl.Pause();
            }
        }

        public void RunProtocol(double timeoutInMin)
        {
            try
            {
                var result = this.bioHandlerRemoteControl.RunProtocol();
                this.TraceLog($"RunProtocol-{result}");
                System.Threading.Thread.Sleep((int)timeoutInMin);
            }
            catch (Exception exception)
            {
                this.TraceLog($"RunProtocol-Exception");
            }
        }

        public void SetVariables(List<Variable> variables)
        {
            throw new NotImplementedException();
        }

        public void Stop()
        {
            if (bioHandlerRemoteControl.GetStatus().Runing)
            {
                bioHandlerRemoteControl.Stop();
            }
        }
    }
}
