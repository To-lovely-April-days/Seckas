
// Type: Sagian.Controls.Testing.TestingWizard




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Utilities;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class TestingWizard : IDisposable
  {
    private TestingWizardPlan _Plan;
    private TestPlanState _CurrentState;
    private TimeSpan _PreviousTimeElapsed = TimeSpan.Zero;
    private ScriptSerializer ScriptSerializer = (ScriptSerializer) null;
    [NonSerialized]
    private object ScriptObject = (object) null;
    private TestStepQueue Queue = new TestStepQueue();
    [NonSerialized]
    private TestingScript Script = new TestingScript();
    [NonSerialized]
    private TestingWizard.TestingWizardThread ThreadClass;
    [NonSerialized]
    private PollTimer _TimeElapsedSinceStart = new PollTimer();
    [NonSerialized]
    private Form _OwnerForm = (Form) null;
    [NonSerialized]
    private SyncWindow _SyncWin;

    public TestingWizardPlan Plan => this._Plan;

    public TestPlanState CurrentState => this._CurrentState;

    public SyncWindow SyncWin
    {
      get
      {
        if (this._SyncWin == null)
          this._SyncWin = new SyncWindow();
        return this._SyncWin;
      }
    }

    public TestingWizard(TestingWizardPlan plan)
    {
      this._Plan = plan;
      this._CurrentState = TestPlanState.Initial(plan);
      this.ThreadClass = new TestingWizard.TestingWizardThread(this);
    }

    public TimeSpan ExecutionTime => this._PreviousTimeElapsed + this._TimeElapsedSinceStart.TimeElapsed;

    public bool PlanIsOpen => this.ThreadClass != null && this.ThreadClass.Form != null && !this.ThreadClass.Form.IsDisposed && this.ThreadClass.Form.Visible;

    public Form OwnerForm
    {
      get => this._OwnerForm;
      set => this._OwnerForm = value;
    }

    internal object GetScriptObject() => this.ScriptObject;

    public void ExportResults(string filename)
    {
      try
      {
        XmlDocument xml = new XmlDocument();
        xml.Load(this.Plan.PlanInfo.LoadedFrom);
        new TestingWizardXML(xml, filename).SaveResults(this.Plan, this.ExecutionTime);
        xml.Save(filename);
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show((IWin32Window) this.OwnerForm, ex.Message, "Can't export results", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      }
    }

    public void SaveState(string filename)
    {
      try
      {
        this.PrepareSaveState();
        using (Stream serializationStream = (Stream) File.Create(filename))
          new BinaryFormatter().Serialize(serializationStream, (object) this);
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show((IWin32Window) this.OwnerForm, ex.Message, "Can't save state", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      }
    }

    public bool RestartFromPreviousState(TestingErrorCollection errors, params object[] args)
    {
      this._TimeElapsedSinceStart = new PollTimer();
      this._TimeElapsedSinceStart.Start();
      this.Script = new TestingScript();
      this.ThreadClass = new TestingWizard.TestingWizardThread(this);
      if (!this.InitializeContext(errors, args))
        return false;
      this.ThreadClass.Start();
      this.RunCurrentStep();
      return true;
    }

    public void PrepareSaveState()
    {
      this._PreviousTimeElapsed = this.ExecutionTime;
      bool paused = this._TimeElapsedSinceStart.Paused;
      this._TimeElapsedSinceStart.Restart();
      if (paused)
        this._TimeElapsedSinceStart.Pause();
      this.ScriptSerializer = new ScriptSerializer();
      this.ScriptSerializer.Serialize(this.ScriptObject);
    }

    public void RunPlan()
    {
      this._TimeElapsedSinceStart.Restart();
      this.CurrentState.ActiveStep = (TestPlanStep) null;
      this.Queue.Clear();
      foreach (TestPlanStep step in (CollectionBase) this.Plan.Setup)
      {
        this.Queue.Enqueue((StepEntry) step);
        step.AbortOnFailure = true;
      }
      foreach (StepEntry step in (CollectionBase) this.Plan.Steps)
        this.Queue.Enqueue(step);
      foreach (StepEntry step in (CollectionBase) this.Queue.Steps)
      {
        if (step is InteractiveStep)
          ((InteractiveStep) step).PreProcess(this, this.Plan);
      }
      this.ThreadClass.Start();
      this.RunNextStep();
    }

    public bool SendResultsInEmail()
    {
      string str = Path.Combine(Path.GetTempPath(), Path.GetFileName(this.Plan.PlanInfo.LoadedFrom));
      try
      {
        if (!this.SaveToXMLWithRetry(str))
          return false;
        using (SendMailForm sendMailForm = new SendMailForm())
        {
          sendMailForm.XMLName = Path.GetFileName(this.Plan.PlanInfo.LoadedFrom);
          sendMailForm.XMLFile = str;
          sendMailForm.SendToAddress = this.Plan.PlanInfo.AuthorEmail;
          return sendMailForm.ShowDialog((IWin32Window) this.OwnerForm) == DialogResult.OK;
        }
      }
      finally
      {
        try
        {
          File.Delete(str);
        }
        catch
        {
        }
      }
    }

    private bool SaveToXMLWithRetry(string filename)
    {
      DialogResult dialogResult1 = DialogResult.OK;
      DialogResult dialogResult2;
      do
      {
        try
        {
          dialogResult1 = DialogResult.OK;
          this.SavePlanToXML(filename);
          return true;
        }
        catch (Exception ex)
        {
          dialogResult2 = MessageBox.Show((IWin32Window) this.OwnerForm, ex.Message, "Save to XML failed", MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand);
        }
      }
      while (dialogResult2 == DialogResult.Retry);
      return false;
    }

    public void AskWhatToDoWithResults(bool fail)
    {
      string str = "What would you like to do with the results?";
      switch (MessageBoxEx.Show(this.OwnerForm, !fail ? string.Format("The test plan has completed ({0} {1} failed).  {2}", (object) this.Queue.FailureCount, this.Queue.FailureCount == 1 ? (object) "step" : (object) "steps", (object) str) : string.Format("The test plan was aborted prematurely ({0} {1} failed).  {2}", (object) this.Queue.FailureCount, this.Queue.FailureCount == 1 ? (object) "step" : (object) "steps", (object) str), fail ? "Plan Aborted" : "Plan Completed", MessageBoxIcon.Question, new string[3]
      {
        "Send E-mail",
        "Save to Disk",
        "Don't Save"
      }))
      {
        case 0:
          if (this.SendResultsInEmail())
            break;
          this.AskWhatToDoWithResults(fail);
          break;
        case 1:
          DialogResult dialogResult;
          do
          {
            try
            {
              dialogResult = DialogResult.OK;
              this.SavePlanToXML();
            }
            catch (Exception ex)
            {
              dialogResult = MessageBox.Show((IWin32Window) this.OwnerForm, ex.Message, "Save to XML failed", MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand);
            }
          }
          while (dialogResult == DialogResult.Retry);
          break;
      }
    }

    public void Finish(bool fail)
    {
      this.HideForm();
      this.ThreadClass.Stop();
      if (this.OwnerForm != null)
        this.OwnerForm.Activate();
      this.AskWhatToDoWithResults(fail);
    }

    public bool InitializeContext(TestingErrorCollection errors, params object[] args)
    {
      this.Plan.InitializeSteps(this, this.Script);
      this.Script.Initialize(this.Plan.Context, this.Plan.Setup, this.Plan.Steps);
      if (!this.Script.Compile(errors))
        return false;
      if (this.ScriptObject == null)
      {
        this.Script.InstantiateObject();
        this.ScriptObject = this.Script.TheObject;
      }
      else
        this.Script.TheObject = this.ScriptObject;
      if (this.ScriptSerializer != null)
        this.ScriptSerializer.Deserialize(this.ScriptObject);
      try
      {
        this.Script.SetParameters((IWin32Window) this.OwnerForm, Path.GetDirectoryName(this.Plan.PlanInfo.LoadedFrom), args);
      }
      catch (Exception ex)
      {
        errors.Add(new TestingError("Parameters in <context> don't match expected parameters"));
        return false;
      }
      return true;
    }

    public bool RequestClose()
    {
      this.HideForm();
      if (this.OwnerForm != null)
      {
        this.OwnerForm.Activate();
        this.OwnerForm.BringToFront();
      }
      DialogResult dialogResult;
      try
      {
        dialogResult = MessageBox.Show((IWin32Window) this.OwnerForm, "You have not completed the test plan.  Are you sure you want to abort?", "Close Testing Wizard?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
      }
      finally
      {
        this.ShowForm();
      }
      if (dialogResult != DialogResult.Yes)
        return false;
      this.Finish(true);
      return true;
    }

    public void RunNextStep()
    {
      if (this.CurrentState.ActiveStep != null)
        this.CurrentState.ActiveStep.HasRun = true;
      if (!this.Queue.AdvanceTip())
      {
        this.Finish(false);
      }
      else
      {
        this.CurrentState.ActiveStep = this.Queue.Peek();
        if (!this.RunCurrentStep())
        {
          this.Finish(true);
        }
        else
        {
          if (this.CurrentState.ActiveStep is InteractiveStep || !this.CurrentState.ActiveStep.Passed)
            return;
          this.RunNextStep();
        }
      }
    }

    public bool RunCurrentStep()
    {
      this.ThreadClass.Form.BeginInvoke((Delegate) new TestingWizardForm.ShowStepHandler(this.ThreadClass.Form.ShowStep), (object) this, (object) this.CurrentState.ActiveStep, (object) this.Plan.PlanInfo.Title, (object) this.Queue.InteractiveStepIndex, (object) this.Plan.Steps.InteractiveStepCount, (object) this.CurrentState.IsOnFinalStep);
      this.ShowForm();
      if (!(this.CurrentState.ActiveStep is InteractiveStep))
      {
        this.HideForm();
        if (!this.CurrentState.ActiveStep.HasRun || !this.CurrentState.ActiveStep.Passed)
        {
          if (!this.CurrentState.ActiveStep.HasRun)
            return this.RunCodeStep(this.CurrentState.ActiveStep);
          this.ShowCodeStep(this.CurrentState.ActiveStep);
        }
      }
      return true;
    }

    public void SavePlanToXML()
    {
      using (SaveFileDialog saveFileDialog = new SaveFileDialog())
      {
        saveFileDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
        if (saveFileDialog.ShowDialog() != DialogResult.OK)
          return;
        this.SavePlanToXML(saveFileDialog.FileName);
      }
    }

    public void SavePlanToXML(string filename)
    {
      XmlDocument xml = new XmlDocument();
      xml.Load(this.Plan.PlanInfo.LoadedFrom);
      new TestingWizardXML(xml, filename).SaveResults(this.Plan, this.ExecutionTime);
      xml.Save(filename);
    }

    public bool RunCodeStep(TestPlanStep step)
    {
      step.Comment = string.Empty;
      step.Passed = true;
      try
      {
        if (step is LogStep)
          ((LogStep) step).PreProcess(this, this.Plan);
        if (step is CodeStep step1)
        {
          if (step1.ShowProgress)
            TestingUtils.ShowProgress("Please wait...", string.Format("{0}:\r\n\r\n{1}", step is AssertStep ? (object) "Running assert step" : (object) "Running code step", (object) step1.StepDescription));
          try
          {
            if (step1.DoNotBlock)
              this.DelayedRun(step1);
            else
              this.RunScriptStep(step);
          }
          finally
          {
            if (step1 != null && step1.ShowProgress)
              TestingUtils.HideProgress();
          }
        }
      }
      catch (Exception ex)
      {
        step.Passed = false;
        step.Comment = ex.GetBaseException().ToString();
        string str = step.StepDescription == string.Empty ? string.Empty : "(" + step.StepDescription + ") ";
        if (step.AbortOnFailure)
        {
          this.ThreadClass.ShowErrorDialog(new TestingErrorCollection(new TestingError[1]
          {
            new TestingError(string.Format("{0} step {1}failed: {2}", (object) step.Type, (object) str, (object) ex.GetBaseException().Message))
          }));
          return false;
        }
        step.HasRun = true;
        this.ShowCodeStep(step);
        return true;
      }
      return true;
    }

    private void ShowCodeStep(TestPlanStep step)
    {
      this.ThreadClass.Form.BeginInvoke((Delegate) new TestingWizardForm.ShowStepHandler(this.ThreadClass.Form.ShowStep), (object) this, (object) step, (object) this.Plan.PlanInfo.Title, (object) this.Queue.StepIndex, (object) this.Plan.Steps.Count, (object) this.CurrentState.IsOnFinalStep);
      this.ShowForm();
    }

    private void DelayedRun(CodeStep step)
    {
      if (this.OwnerForm != null)
        this.OwnerForm.BeginInvoke((Delegate) new TestingWizard.StepHandler(this.RunScriptStep), (object) step);
      else
        this.SyncWin.BeginInvoke((Delegate) new TestingWizard.StepHandler(this.RunScriptStep), (object) step);
    }

    private void RunScriptStep(TestPlanStep step) => this.Script.Run(step);

    public void ShowForm() => this.ThreadClass.Form.Enabled = true;

    public void HideForm() => this.ThreadClass.Form.Enabled = false;

    public void Dispose()
    {
      if (this.ThreadClass != null)
      {
        this.ThreadClass.Dispose();
        this.ThreadClass = (TestingWizard.TestingWizardThread) null;
      }
      if (this._SyncWin == null)
        return;
      this._SyncWin.Dispose();
      this._SyncWin = (SyncWindow) null;
    }

    private void OnRerunClicked(object sender, EventArgs e)
    {
      if (!this.RunCodeStep(this.CurrentState.ActiveStep))
        return;
      this.ShowCodeStep(this.CurrentState.ActiveStep);
    }

    private void OnNextClicked(object sender, EventArgs e)
    {
      if (this.Queue.CurrentStepIsTip)
      {
        this.RunNextStep();
      }
      else
      {
        this.Queue.GoForward();
        this.CurrentState.ActiveStep = this.Queue.Peek();
        this.RunCurrentStep();
      }
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
      this.Queue.GoBack();
      this.CurrentState.ActiveStep = this.Queue.Peek();
      this.RunCurrentStep();
    }

    private void OnFailStep(object sender, EventArgs e)
    {
      this.CurrentState.ActiveStep.Passed = false;
      this.ThreadClass.UpdateFormState();
      if (!this.CurrentState.ActiveStep.AbortOnFailure)
        return;
      this.Finish(true);
    }

    private void OnFailPlan(object sender, EventArgs e)
    {
      this.CurrentState.ActiveStep.Passed = false;
      this.ThreadClass.UpdateFormState();
      this.Finish(true);
    }

    private void OnCommentChanged(object sender, CommentChangedEventArgs e)
    {
      if (this.CurrentState.ActiveStep == null)
        return;
      this.CurrentState.ActiveStep.Comment = e.Comment;
    }

    private void OnJumpToStep(object sender, StepEventArgs e)
    {
      this.CurrentState.ActiveStep = e.Step;
      this.Queue.JumpTo(e.Step);
      this.RunCurrentStep();
      this.ThreadClass.UpdateFormState();
    }

    private void OnUnfailStep(object sender, EventArgs e)
    {
      if (this.CurrentState.ActiveStep != null)
        this.CurrentState.ActiveStep.Passed = true;
      this.ThreadClass.UpdateFormState();
    }

    private void Pause(object sender, EventArgs e) => this._TimeElapsedSinceStart.Pause();

    private void Resume(object sender, EventArgs e) => this._TimeElapsedSinceStart.Unpause();

    protected class TestingWizardThread : IDisposable
    {
      public bool IsClosing = false;
      public TestingWizardForm Form;
      private Thread Thread;
      private TestingWizard Wizard;
      private SyncWindow SyncWin;
      private ManualResetEvent FormWasLoaded;

      public TestingWizardThread(TestingWizard wizard)
      {
        this.Wizard = wizard;
        this.SyncWin = new SyncWindow();
        this.FormWasLoaded = new ManualResetEvent(false);
        this.FormWasLoaded.Reset();
      }

      public void Start()
      {
        this.Thread = new Thread(new ThreadStart(this.OnStartThread));
        this.Thread.Name = "TestingWizardUIThread";
        this.Thread.IsBackground = true;
        this.Thread.Start();
        this.FormWasLoaded.WaitOne();
      }

      public void Stop()
      {
        this.IsClosing = true;
        if (this.Thread == null)
          return;
        this.UnhookFormEvents();
        this.Form.Close();
        this.Thread = (Thread) null;
      }

      private void OnStartThread()
      {
        this.Form = TestingWizardForm.Create(this.Wizard.Plan);
        try
        {
          this.HookFormEvents();
          int num = (int) this.Form.ShowDialog();
        }
        finally
        {
          this.Form.Dispose();
        }
      }

      private void HookFormEvents()
      {
        this.Form.NextClicked += new EventHandler(this.OnNextClicked);
        this.Form.BackClicked += new EventHandler(this.OnBackClicked);
        this.Form.FailStep += new EventHandler(this.OnFailStep);
        this.Form.FailPlan += new EventHandler(this.OnFailPlan);
        this.Form.Load += new EventHandler(this.OnFormLoaded);
        this.Form.CommentChanged += new CommentChangedEventHandler(this.OnCommentChanged);
        this.Form.JumpToStep += new StepEventHandler(this.OnJumpToStep);
        this.Form.UnFailStep += new EventHandler(this.OnUnfailStep);
        this.Form.RequestExecutionTime += new RequestExecutionTimeEventHandler(this.OnRequestExecutionTime);
        this.Form.Closing += new CancelEventHandler(this.OnFormClosing);
        this.Form.Pause += new EventHandler(this.OnPause);
        this.Form.Resume += new EventHandler(this.OnResume);
        this.Form.SaveResults += new SaveFileEventHandler(this.OnSaveResults);
        this.Form.SaveState += new SaveFileEventHandler(this.OnSaveState);
        this.Form.RerunClicked += new EventHandler(this.OnRerunClicked);
      }

      private void UnhookFormEvents()
      {
        this.Form.NextClicked -= new EventHandler(this.OnNextClicked);
        this.Form.BackClicked -= new EventHandler(this.OnBackClicked);
        this.Form.FailStep -= new EventHandler(this.OnFailStep);
        this.Form.FailPlan -= new EventHandler(this.OnFailPlan);
        this.Form.Load -= new EventHandler(this.OnFormLoaded);
        this.Form.CommentChanged -= new CommentChangedEventHandler(this.OnCommentChanged);
        this.Form.JumpToStep -= new StepEventHandler(this.OnJumpToStep);
        this.Form.UnFailStep -= new EventHandler(this.OnUnfailStep);
        this.Form.RequestExecutionTime -= new RequestExecutionTimeEventHandler(this.OnRequestExecutionTime);
        this.Form.Closing -= new CancelEventHandler(this.OnFormClosing);
        this.Form.Pause -= new EventHandler(this.OnPause);
        this.Form.Resume -= new EventHandler(this.OnResume);
        this.Form.SaveResults -= new SaveFileEventHandler(this.OnSaveResults);
        this.Form.SaveState -= new SaveFileEventHandler(this.OnSaveState);
        this.Form.RerunClicked -= new EventHandler(this.OnRerunClicked);
      }

      public void ShowErrorDialog(TestingErrorCollection errors)
      {
        this.FormWasLoaded.Reset();
        this.Form.BeginInvoke((Delegate) new TestingWizard.TestingErrorCollectionHandler(this.OnShowErrorDialog), (object) errors);
        this.FormWasLoaded.WaitOne();
      }

      public void UpdateFormState() => this.Form.BeginInvoke((Delegate) new TestingWizard.NoArgHandler(this.Form.UpdateState));

      private void OnShowErrorDialog(TestingErrorCollection errors)
      {
        using (TestingErrorForm testingErrorForm = TestingErrorForm.Create(errors))
        {
          int num = (int) testingErrorForm.ShowDialog((IWin32Window) this.Form);
        }
        this.FormWasLoaded.Set();
      }

      private void OnFormLoaded(object sender, EventArgs e) => this.FormWasLoaded.Set();

      private void OnNextClicked(object sender, EventArgs e) => this.SyncWin.BeginInvoke((Delegate) new EventHandler(this.Wizard.OnNextClicked), sender, (object) e);

      private void OnBackClicked(object sender, EventArgs e) => this.SyncWin.BeginInvoke((Delegate) new EventHandler(this.Wizard.OnBackClicked), sender, (object) e);

      private void OnFailStep(object sender, EventArgs e) => this.SyncWin.BeginInvoke((Delegate) new EventHandler(this.Wizard.OnFailStep), sender, (object) e);

      private void OnFailPlan(object sender, EventArgs e) => this.SyncWin.BeginInvoke((Delegate) new EventHandler(this.Wizard.OnFailPlan), sender, (object) e);

      private void OnCommentChanged(object sender, CommentChangedEventArgs e) => this.SyncWin.BeginInvoke((Delegate) new CommentChangedEventHandler(this.Wizard.OnCommentChanged), sender, (object) e);

      private void OnJumpToStep(object sender, StepEventArgs e) => this.SyncWin.BeginInvoke((Delegate) new StepEventHandler(this.Wizard.OnJumpToStep), sender, (object) e);

      private void OnUnfailStep(object sender, EventArgs e) => this.SyncWin.BeginInvoke((Delegate) new EventHandler(this.Wizard.OnUnfailStep), sender, (object) e);

      private void OnFormClosing(object sender, CancelEventArgs e)
      {
        e.Cancel = true;
        if (this.IsClosing)
          return;
        this.SyncWin.BeginInvoke((Delegate) new TestingWizard.NoArgBoolHandler(this.Wizard.RequestClose));
      }

      private void OnRequestExecutionTime(object sender, RequestExecutionTimeEventArgs e) => e.Time = this.Wizard.ExecutionTime;

      private void OnPause(object sender, EventArgs e)
      {
        this.Form.SetPause(true);
        this.SyncWin.BeginInvoke((Delegate) new EventHandler(this.Wizard.Pause), sender, (object) e);
      }

      private void OnResume(object sender, EventArgs e)
      {
        this.Form.SetPause(false);
        this.SyncWin.BeginInvoke((Delegate) new EventHandler(this.Wizard.Resume), sender, (object) e);
      }

      private void OnSaveResults(object sender, SaveFileEventArgs e) => this.SyncWin.BeginInvoke((Delegate) new TestingWizard.TestingWizardThread.StringArgHandler(this.Wizard.ExportResults), (object) e.Filename);

      private void OnSaveState(object sender, SaveFileEventArgs e) => this.SyncWin.BeginInvoke((Delegate) new TestingWizard.TestingWizardThread.StringArgHandler(this.Wizard.SaveState), (object) e.Filename);

      private void OnRerunClicked(object sender, EventArgs e) => this.SyncWin.BeginInvoke((Delegate) new EventHandler(this.Wizard.OnRerunClicked), sender, (object) e);

      public void Dispose()
      {
        this.Stop();
        if (this.SyncWin == null)
          return;
        this.SyncWin.Dispose();
        this.SyncWin = (SyncWindow) null;
      }

      public delegate void StringArgHandler(string s);
    }

    public delegate void NoArgHandler();

    public delegate bool NoArgBoolHandler();

    public delegate void TestingErrorCollectionHandler(TestingErrorCollection errors);

    public delegate void StepHandler(TestPlanStep step);
  }
}
