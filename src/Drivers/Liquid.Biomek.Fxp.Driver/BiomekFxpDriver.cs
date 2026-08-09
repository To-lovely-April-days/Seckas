using FXControlLib;
using Othros;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Thermo.Automation.Devices.Components.Thermo.ActiveXWrapper;
using Workspace;

namespace Liquid.Biomek.Fxp.Driver
{

    public class BiomekFxpDriver : IDisposable
    {
        public void Log(string message)
        {
            if (this.TraceLog != null)
            {
                this.TraceLog(message);
            }
        }


        private Action<string> TraceLog;

        //核心引用
        private FXControl control;
        private IActiveXEvent activeXEvent;
        private Dictionary<int, IDialogRequest> activeDialogs = new Dictionary<int, IDialogRequest>();
        private MethodFile currentMethod;
        private IContainer components;

        private WorkspaceFile CurrentWorkspace => this.control != null ? this.control.CurrentWorkspace : (WorkspaceFile)null;

        private IWorkspaceObject WorkspaceObject => this.control != null ? this.control.CurrentWorkspace.WorkspaceObject as IWorkspaceObject : (IWorkspaceObject)null;

        private Dictionary<int, IDialogRequest> ActiveDialogs => this.activeDialogs;


        public BiomekFxpDriver(Action<string> traceLog)
        {
            this.TraceLog = traceLog;

            this.components = (IContainer)new Container();

            //绑定事件的实现
            this.control = (FXControl)new FXControlClass();
            this.control.AbortOnUnhandledError = false;
            //开始执行
            this.control.OnExecute += FXControl_OnExecute;
            //执行完成
            this.control.OnExecutionCompleted += FXControl_OnExecutionCompleted;
            //报错
            this.control.OnError += FXControl_OnError;
            //Dialog
            this.control.OnDialog += FXControl_OnDialog;
            this.control.OnDialogCompleted += FXControl_OnDialogCompleted;
            this.control.OnAbort += FXControl_OnAbort;
            //函数
            this.currentMethod = this.control.CurrentMethod;
            //打开
            this.currentMethod.OnOpened += CurrentMethod_OnOpened;
            //关闭
            this.currentMethod.OnClosed += CurrentMethod_OnClosed;
        }

        #region 事件方法

        private void FXControl_OnExecute()
        {
            TraceLog("=OnExecute");
            if (OperationContext.Current != null)
                this.activeXEvent = OperationContext.Current.GetCallbackChannel<IActiveXEvent>();
            TraceLog("{Method started}");
            this.activeXEvent.Raise("OnExecute", new object[0]);
        }

        private void FXControl_OnExecutionCompleted(bool success, string message)
        {
            TraceLog("=OnExecutionCompleted");
            if (OperationContext.Current != null)
                this.activeXEvent = OperationContext.Current.GetCallbackChannel<IActiveXEvent>();
            TraceLog("{Method completed}");
            this.activeXEvent.Raise("OnExecutionCompleted", new object[2]
            {
        (object) success,
        (object) this.SafeString(message)
            });
        }

        private void FXControl_OnError(IDialogRequest error)
        {
            TraceLog("=OnError");
            if (OperationContext.Current != null)
                this.activeXEvent = OperationContext.Current.GetCallbackChannel<IActiveXEvent>();
            lock (this.ActiveDialogs)
                this.ActiveDialogs.Add(error.ID, error);
            TraceLog("{Error Occurred}");
            string empty = string.Empty;
            for (int Index = 0; Index < error.Options.Count; ++Index)
            {
                if (!string.IsNullOrEmpty(empty))
                    empty += "~";
                empty += error.Options[Index].ToString();
            }
            this.activeXEvent.Raise("OnError", new object[3]
            {
        (object) error.ID,
        (object) this.SafeString(error.Text),
        (object) empty
            });
        }

        private void FXControl_OnDialog(IDialogRequest dialog)
        {
            TraceLog("=OnDialog");
            if (OperationContext.Current != null)
                this.activeXEvent = OperationContext.Current.GetCallbackChannel<IActiveXEvent>();
            lock (this.ActiveDialogs)
                this.ActiveDialogs.Add(dialog.ID, dialog);
            string empty = string.Empty;
            for (int Index = 0; Index < dialog.Options.Count; ++Index)
            {
                if (!string.IsNullOrEmpty(empty))
                    empty += "~";
                empty += dialog.Options[Index].ToString();
            }
            this.activeXEvent.Raise("OnDialog", new object[3]
            {
        (object) dialog.ID,
        (object) this.SafeString(dialog.Text),
        (object) empty
            });
        }

        private void FXControl_OnDialogCompleted(string sButton, int lID, string sInput)
        {
            TraceLog("=OnDialogCompleted");
            if (OperationContext.Current != null)
                this.activeXEvent = OperationContext.Current.GetCallbackChannel<IActiveXEvent>();
            lock (this.ActiveDialogs)
                this.ActiveDialogs.Remove(lID);
            this.activeXEvent.Raise("OnDialogCompleted", new object[3]
            {
        (object) lID,
        (object) this.SafeString(sButton),
        (object) this.SafeString(sInput)
            });
        }

        private void FXControl_OnAbort()
        {
            TraceLog("=OnAbort");
            if (OperationContext.Current != null)
                this.activeXEvent = OperationContext.Current.GetCallbackChannel<IActiveXEvent>();
            this.activeXEvent.Raise("OnAbort", new object[0]);
        }

        private void CurrentMethod_OnClosed()
        {
            TraceLog("=OnClosed");
            if (OperationContext.Current != null)
                this.activeXEvent = OperationContext.Current.GetCallbackChannel<IActiveXEvent>();
            this.activeXEvent.Raise("OnClosed", new object[0]);
        }

        private void CurrentMethod_OnOpened(string fileName)
        {
            TraceLog("=OnOpened");
            if (OperationContext.Current != null)
                this.activeXEvent = OperationContext.Current.GetCallbackChannel<IActiveXEvent>();
            this.activeXEvent.Raise("OnOpened", new object[1]
            {
        (object) this.SafeString(fileName)
            });
        }

        private void OpenBiomekWorkspace()
        {
            TraceLog(nameof(OpenBiomekWorkspace));
            if (this.control == null)
                return;
            try
            {
                TraceLog("WorkSpace: " + this.control.CurrentWorkspace.Filename);
            }
            catch
            {
                TraceLog("Could not find a valid Workspace");
            }
            if (this.control.CurrentWorkspace.Opened)
                return;
            TraceLog("{Opening workspace}");
            this.control.CurrentWorkspace.Open(System.Type.Missing, (object)OpenWorkspaceOptions.IgnoreRecoveryFile);
            TraceLog("{Workspace Opened}");
        }

        private void OpenBiomekProject(string project)
        {
            TraceLog("project=" + project);
            if (this.control == null)
                return;
            this.OpenBiomekWorkspace();
            if (!(this.WorkspaceObject.CurrentProject != project))
                return;
            this.WorkspaceObject.CurrentProject = project;
        }

        private IVariantDictionary GetBaseDictionary()
        {
            IVariantDictionary baseDictionary = (IVariantDictionary)null;
            if (this.control != null && this.control.CurrentWorkspace.Data is IEEOR data)
                baseDictionary = data.VariantDictionary;
            return baseDictionary;
        }

        private IVariantDictionary GetDictionary(
          string key,
          IVariantDictionary dictionary)
        {
            IVariantDictionary dictionary1 = dictionary;
            for (int Index = 0; Index < dictionary.Count; ++Index)
            {
                if (string.Compare(dictionary.get_Keys(Index), key) == 0)
                {
                    dictionary1 = dictionary.get_Values(Index) as IVariantDictionary;
                    break;
                }
            }
            return dictionary1;
        }

        private IVariantDictionary GetDeckPositionsDictionary(bool isRuntime)
        {
            IVariantDictionary dictionary = this.GetBaseDictionary();
            List<string> stringList = new List<string>();
            stringList.Add("Devices");
            stringList.Add("Pipettor1");
            stringList.Add("Deck");
            if (!isRuntime)
                stringList.Add("Positions");
            else
                stringList.Add("RT_Positions");
            foreach (string key in stringList)
                dictionary = this.GetDictionary(key, dictionary);
            return dictionary;
        }

        private static BiomekErrorCode ConvertErrorCode(int comErrorCode)
        {
            switch ((uint)comErrorCode)
            {
                case 2147500037:
                    return BiomekErrorCode.FxFail;
                case 2147549183:
                    return BiomekErrorCode.FxInvalidProject;
                case 2147746304:
                    return BiomekErrorCode.FxMutexUsed;
                case 2147746305:
                    return BiomekErrorCode.FxMutexFailed;
                case 2147746306:
                    return BiomekErrorCode.FxInvalidName;
                case 2147746307:
                    return BiomekErrorCode.FxNoFile;
                case 2147746308:
                    return BiomekErrorCode.FxCantOpen;
                case 2147746309:
                    return BiomekErrorCode.FxInvalidWkspContents;
                case 2147746310:
                    return BiomekErrorCode.FxMRU;
                case 2147746311:
                    return BiomekErrorCode.FxNoWorkspace;
                case 2147746316:
                    return BiomekErrorCode.FxNoMethod;
                case 2147746317:
                    return BiomekErrorCode.FxNoVarOverride;
                case 2147746320:
                    return BiomekErrorCode.FxBusy;
                default:
                    return BiomekErrorCode.FxUnknown;
            }
        }
        #endregion


        private string SafeString(string s) => s == null ? string.Empty : s;


        #region 重点方法
        public string[] GetSetupInfo()
        {
            List<string> stringList = new List<string>();
            try
            {
                TraceLog("LoadSetupInfo");
                this.OpenBiomekWorkspace();
                IVariantDictionary baseDictionary = this.GetBaseDictionary();
                for (int Index1 = 0; Index1 < baseDictionary.Count; ++Index1)
                {
                    string strA = baseDictionary.get_Keys(Index1);
                    if (string.Compare(strA, "HardwareSetupInfo", true) == 0)
                    {
                        IVariantDictionary variantDictionary = baseDictionary.get_Values(Index1) as IVariantDictionary;
                        for (int Index2 = 0; Index2 < variantDictionary.Count; ++Index2)
                        {
                            if (string.Compare(variantDictionary.get_Keys(Index2), "InstrumentDescription", true) == 0)
                            {
                                stringList.Add("ModelDescription~" + variantDictionary.get_Values(Index2).ToString());
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (string.Compare(strA, "Version", true) == 0)
                        {
                            stringList.Add("SoftwareVersion~" + baseDictionary.get_Values(Index1).ToString());
                            break;
                        }
                        if (string.Compare(strA, "Devices", true) == 0)
                        {
                            bool flag = false;
                            IVariantDictionary variantDictionary1 = baseDictionary.get_Values(Index1) as IVariantDictionary;
                            for (int Index3 = 0; Index3 < variantDictionary1.Count; ++Index3)
                            {
                                if (string.Compare(variantDictionary1.get_Keys(Index3), "Pipettor1", true) == 0)
                                {
                                    IVariantDictionary variantDictionary2 = variantDictionary1.get_Values(Index3) as IVariantDictionary;
                                    for (int Index4 = 0; Index4 < variantDictionary2.Count; ++Index4)
                                    {
                                        if (string.Compare(variantDictionary2.get_Keys(Index4), "SerialNumber", true) == 0)
                                        {
                                            stringList.Add("SerialNumber~" + variantDictionary2.get_Values(Index4).ToString());
                                            flag = true;
                                            break;
                                        }
                                    }
                                }
                                if (flag)
                                    break;
                            }
                        }
                    }
                }
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
            string[] array = new string[stringList.Count];
            stringList.CopyTo(array, 0);
            return array;
        }

        public string GetMode()
        {
            string empty = string.Empty;
            try
            {
                TraceLog("GetBiomekMode");
                this.OpenBiomekWorkspace();
                IVariantDictionary dictionary = this.GetBaseDictionary();
                List<string> stringList = new List<string>();
                stringList.Add("Devices");
                stringList.Add("Pipettor1");
                stringList.Add("PipettorObject");
                stringList.Add("Channel");
                int num = 0;
                foreach (string key in stringList)
                {
                    dictionary = this.GetDictionary(key, dictionary);
                    TraceLog("GetDictionary " + (object)num++);
                }
                for (int Index = 0; Index < dictionary.Count; ++Index)
                {
                    TraceLog("Looking for Port " + (object)Index);
                    if (string.Compare(dictionary.get_Keys(Index), "Port") == 0)
                    {
                        empty = dictionary.get_Values(Index).ToString();
                        break;
                    }
                }
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
            return empty;
        }

        public string[] LoadLabwareTypes()
        {
            List<string> stringList = new List<string>();
            try
            {
                TraceLog("LoadBiomekLabwareTypes");
                IVariantDictionary dictionary = this.GetDictionary("LabwareClassTypes", this.GetBaseDictionary());
                for (int Index = 0; Index < dictionary.Count; ++Index)
                {
                    stringList.Add(dictionary.get_Keys(Index));
                    TraceLog("LabwareTypes=" + dictionary.get_Keys(Index));
                }
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
            string[] array = new string[stringList.Count];
            stringList.CopyTo(array, 0);
            return array;
        }

        public string[] LoadLabwareList()
        {
            List<string> stringList = new List<string>();
            try
            {
                TraceLog("LoadBiomekLabwareList");
                IVariantDictionary dictionary = this.GetDictionary("LabwareClasses", this.GetBaseDictionary());
                for (int Index = 0; Index < dictionary.Count; ++Index)
                {
                    stringList.Add(dictionary.get_Keys(Index));
                    TraceLog("LabwareList=" + dictionary.get_Keys(Index));
                }
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
            string[] array = new string[stringList.Count];
            stringList.CopyTo(array, 0);
            return array;
        }

        public string[] LoadLiquidTypes()
        {
            List<string> stringList = new List<string>();
            try
            {
                TraceLog("LoadBiomekLiquidTypes");
                this.OpenBiomekWorkspace();
                IVariantDictionary dictionary = this.GetDictionary("LiquidTypes", this.GetBaseDictionary());
                for (int Index = 0; Index < dictionary.Count; ++Index)
                {
                    stringList.Add(dictionary.get_Keys(Index));
                    TraceLog("LiquidTypes=" + dictionary.get_Keys(Index));
                }
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
            string[] array = new string[stringList.Count];
            stringList.CopyTo(array, 0);
            return array;
        }

        public string[] LoadDeckPositions()
        {
            List<string> stringList = new List<string>();
            try
            {
                TraceLog("LoadBiomekDeckPositions");
                IVariantDictionary positionsDictionary = this.GetDeckPositionsDictionary(false);
                for (int Index = 0; Index < positionsDictionary.Count; ++Index)
                {
                    stringList.Add(positionsDictionary.get_Keys(Index));
                    TraceLog("DeckPositions=" + positionsDictionary.get_Keys(Index));
                }
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
            string[] array = new string[stringList.Count];
            stringList.CopyTo(array, 0);
            return array;
        }

        public void OverrideMethodVariable(string key, object value)
        {
            try
            {
                this.currentMethod.OverrideVariable(key, value);
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
        }

        public void RunMethod(object waitForCompletion)
        {
            try
            {
                TraceLog("Run");
                this.control.Run(waitForCompletion);
                TraceLog("+Run");
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
        }


        public string[] GetMethods(string project)
        {
            List<string> stringList = new List<string>();
            TraceLog("{LoadBiomekMethods}");
            try
            {
                this.OpenBiomekProject(project);
                if (this.WorkspaceObject.Methods.Count > 0)
                {
                    for (int Index = 0; Index < this.WorkspaceObject.Methods.Count; ++Index)
                    {
                        stringList.Add(this.WorkspaceObject.Methods[Index].Name);
                        TraceLog("method=" + this.WorkspaceObject.Methods[Index].Name);
                    }
                }
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
            string[] array = new string[stringList.Count];
            stringList.CopyTo(array, 0);
            return array;
        }

        public void OpenMethod(string method, string project)
        {
            try
            {
                this.OpenBiomekProject(project);
                TraceLog("OpenBiomekMethod=" + method);
                if (string.Compare(this.currentMethod.Name, method, true) == 0 && this.currentMethod.Opened)
                    return;
                this.currentMethod.Open(method);
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
        }

        public void CloseMethod()
        {
            try
            {
                TraceLog("CloseBiomekMethod");
                if (this.CurrentWorkspace == null || !this.CurrentWorkspace.Opened || !this.currentMethod.Opened)
                    return;
                this.currentMethod.Close();
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
        }

        public void CloseWorkspace()
        {
            try
            {
                TraceLog("CloseBiomekWorkspace");
                this.CloseMethod();
                if (this.CurrentWorkspace == null || !this.CurrentWorkspace.Opened)
                    return;
                this.CurrentWorkspace.Close();
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
        }

        public void AbortMethod()
        {
            try
            {
                TraceLog("Abort");
                this.control.Abort();
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
        }

        public void ShutDown()
        {
            try
            {
                TraceLog(nameof(ShutDown));
                if (this.control == null)
                    return;
                //卸载事件
                this.control.CurrentMethod.Close();
                if (this.WorkspaceObject != null && !string.IsNullOrEmpty(this.WorkspaceObject.CurrentProject))
                    this.WorkspaceObject.CloseProject(false);
                this.control.CurrentWorkspace.Close();
                this.control.OnExecute -= FXControl_OnExecute;
                this.control.OnExecutionCompleted -= FXControl_OnExecutionCompleted;
                this.control.OnError -= FXControl_OnError;
                this.control.OnDialog -= FXControl_OnDialog;
                this.control.OnDialogCompleted -= FXControl_OnDialogCompleted;
                this.control.OnAbort -= FXControl_OnAbort;
                this.currentMethod.OnOpened -= CurrentMethod_OnOpened;
                this.currentMethod.OnClosed -= CurrentMethod_OnClosed;
                this.control.ShutDown();
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
        }

        public void Ping() => Thread.Sleep(50);

        public void RespondToDialog(int id, string option)
        {
            try
            {
                TraceLog(nameof(RespondToDialog));
                lock (this.ActiveDialogs)
                {
                    IDialogRequest dialogRequest = (IDialogRequest)null;
                    if (!this.ActiveDialogs.TryGetValue(id, out dialogRequest) || !dialogRequest.ContainsOption(option))
                        return;
                    dialogRequest.Respond(option);
                }
            }
            catch (COMException ex)
            {
                TraceLog(string.Empty);
                TraceLog("*** Exception ***");
                TraceLog(ex.Message);
                TraceLog(ex.StackTrace);
                BiomekErrorCode errorCode = ConvertErrorCode(ex.ErrorCode);
                throw new FaultException(errorCode.ToString());
            }
        }

        public void Dispose()
        {

        }

        #endregion
    }
}
