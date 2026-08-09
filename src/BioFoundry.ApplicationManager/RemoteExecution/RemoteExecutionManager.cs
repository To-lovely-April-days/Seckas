using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.RemoteExecution
{
    [Export]
    public class RemoteExecutionManager
    {
        public Dictionary<InstrumentCommand, InstrumentCommand> CachedCommandDictionary { get; set; } = new Dictionary<InstrumentCommand, InstrumentCommand>();

        private ProgramManager ProgramManager
        {
            get
            {
                if (this.ProgramManagerPrivate == null)
                {
                    this.ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return this.ProgramManagerPrivate;
            }
        }

        public RemoteExecutionManager()
        {
            this.Ports = new Dictionary<string, TcpIpPort>();
        }

        public InstrumentStatus GetStatus(Instrument instrument)
        {
            InstrumentStatus statusInternal;
            try
            {
                statusInternal = this.GetStatusInternal(instrument);
            }
            catch (Exception ex)
            {
                if (!ex.Message.StartsWith("No TCP/IP response") && !ex.Message.StartsWith("An existing connection was forcibly closed"))
                {
                    throw;
                }
                Log.Trace("Socket exception on remote instrument get status (" + instrument.InstanceName + ") - auto retry.");
                Log.Trace("Shutting down connection.");
                this.Shutdown(instrument);
                Log.Trace("Reconnecting.");
                this.Initialize(instrument);
                this.ExecuteRemoteRecoveryMethod(instrument);
                statusInternal = this.GetStatusInternal(instrument);
            }
            return statusInternal;
        }

        private InstrumentStatus GetStatusInternal(Instrument instrument)
        {
            if (!this.Ports.ContainsKey(instrument.InstanceName))
            {
                return InstrumentStatus.Ready;
            }
            TcpIpPort tcpIpPort = this.Ports[instrument.InstanceName];
            if (!tcpIpPort.HasBeenInitialized)
            {
                return InstrumentStatus.Ready;
            }
            string text = tcpIpPort.Write("Get Status " + instrument.InstanceName).Trim();
            if (text == "Ready")
            {
                return InstrumentStatus.Ready;
            }
            if (text == "Busy")
            {
                return InstrumentStatus.Busy;
            }
            text.StartsWith("Error");
            return InstrumentStatus.Error;
        }

        public void ExecueCommand(Instrument instrument, InstrumentCommand originalInstrumentCommand)
        {
            try
            {
                this.ExecueCommandInternal(instrument, originalInstrumentCommand);
            }
            catch (Exception ex)
            {
                if (!ex.Message.StartsWith("No TCP/IP response") && !ex.Message.StartsWith("An existing connection was forcibly closed"))
                {
                    throw;
                }
                Log.Trace("Socket exception on remote instrument execute (" + instrument.InstanceName + ") - auto retry.");
                Log.Trace("Shutting down connection.");
                this.Shutdown(instrument);
                this.Initialize(instrument);
                Log.Trace("Reconnecting.");
                this.ExecuteRemoteRecoveryMethod(instrument);
                this.ExecueCommandInternal(instrument, originalInstrumentCommand);
            }
        }

        private void ExecuteRemoteRecoveryMethod(Instrument instrument)
        {
            try
            {
                instrument.AfterRemoteReconnectRetry();
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "AfterRemoteReconnectRetry execution failed");
            }
        }

        private void ExecueCommandInternal(Instrument instrument, InstrumentCommand originalInstrumentCommand)
        {
            TcpIpPort tcpIpPort = this.Ports[instrument.InstanceName];
            Program currentProgram = this.ProgramManager.CurrentProgram;
            if (currentProgram == null)
            {
                throw new InvalidOperationException("Could not execute remote command " + originalInstrumentCommand.Name + " as current program was null in this context");
            }
            InstrumentCommand instrumentCommand = null;
            object commandDictionaryLocker = RemoteExecutionManager.CommandDictionaryLocker;
            lock (commandDictionaryLocker)
            {
                if (this.CachedCommandDictionary.Keys.Contains(originalInstrumentCommand))
                {
                    instrumentCommand = this.CachedCommandDictionary[originalInstrumentCommand];
                    using (IEnumerator<VariableBase> enumerator = originalInstrumentCommand.InputParameters.Variables.GetEnumerator())
                    {
                        while (enumerator.MoveNext())
                        {
                            VariableBase input = enumerator.Current;
                            VariableBase variableBase = instrumentCommand.InputParameters.Variables.FirstOrDefault((VariableBase v) => v.Name == input.Name);
                            if (variableBase == null)
                            {
                                instrumentCommand = null;
                                break;
                            }
                            variableBase.BaseValue = input.BaseValue;
                        }
                    }
                }
                if (instrumentCommand == null)
                {
                    instrumentCommand = (originalInstrumentCommand.CreateNewInstance() as InstrumentCommand);
                    this.CachedCommandDictionary[originalInstrumentCommand] = instrumentCommand;
                }
            }
            foreach (VariableBase variableBase2 in instrumentCommand.InputParameters.Variables)
            {
                variableBase2.BaseValue = Variable.ReplaceVariablesInText(variableBase2.BaseValue, currentProgram.Variables);
            }
            foreach (VariableBase variableBase3 in instrumentCommand.OutputParameters.Variables)
            {
                variableBase3.BaseValue = string.Empty;
            }
            string str = Serializer.SerializeToXmlString<InstrumentCommand>(instrumentCommand);
            string text = tcpIpPort.Write("Run " + str).Trim();
            if (text != "Okay")
            {
                throw new InvalidOperationException("Error executing remote command, response was " + text);
            }
        }

        public void ContinueCommand(Instrument instrument, InstrumentCommand instrumentCommand)
        {
            string text = this.Ports[instrument.InstanceName].Write("Continue " + Serializer.SerializeToXmlString<InstrumentCommand>(instrumentCommand)).Trim();
            if (text != "Okay")
            {
                throw new InvalidOperationException("Error executing remote command, response was " + text);
            }
        }

        public string GetOrSetAdditionalProperties(Instrument instrument, string data)
        {
            return this.Ports[instrument.InstanceName].Write("SetAdditionalProperties " + instrument.InstanceName + "*" + data);
        }

        public void Initialize(Instrument instrument)
        {
            if (instrument.IsRemote)
            {
                try
                {
                    if (!this.Ports.ContainsKey(instrument.InstanceName))
                    {
                        this.Ports.Add(instrument.InstanceName, new TcpIpPort());
                    }
                    TcpIpPort tcpIpPort = this.Ports[instrument.InstanceName];
                    if (tcpIpPort.HasBeenInitialized)
                    {
                        tcpIpPort.Close();
                    }
                    tcpIpPort.HostName = instrument.RemoteIP;
                    tcpIpPort.Port = instrument.RemotePort;
                    tcpIpPort.EndOfMessage = "<EndOfBioFoundryMessage>";
                    tcpIpPort.Initialize();
                    tcpIpPort.Write("Initialize " + Serializer.SerializeToXmlString<InstrumentInstance>(new InstrumentInstance(instrument)
                    {
                        IsRemote = false
                    }));
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(string.Concat(new string[]
                    {
                        LanguageManager.Instance.GetLangValue("Could not initialize remote port for"),
                        instrument.InstanceName,
                        " at ",
                        instrument.RemoteIP,
                        ": ",
                        instrument.RemotePort.ToString(),
                        " ",
                        ex.Message
                    }));
                }
            }
        }

        public string GetLastError(Instrument instrument)
        {
            return this.Ports[instrument.InstanceName].Write("Get Last Error " + instrument.InstanceName);
        }

        public void Stop(Instrument instrument)
        {
        }

        public Parameters GetOutputParameters(Instrument instrument)
        {
            return Serializer.DeserializeFromXmlString<Parameters>(this.Ports[instrument.InstanceName].Write("Get Last Output " + instrument.InstanceName));
        }

        public void Shutdown(Instrument instrument)
        {
            if (this.Ports.ContainsKey(instrument.InstanceName))
            {
                TcpIpPort tcpIpPort = this.Ports[instrument.InstanceName];
                tcpIpPort.Write("Shutdown " + instrument.InstanceName);
                tcpIpPort.Close();
            }
        }

        private static object CommandDictionaryLocker = new object();

        private ProgramManager ProgramManagerPrivate;

        private Dictionary<string, TcpIpPort> Ports;
    }
}
