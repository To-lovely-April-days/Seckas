
// Type: Sagian.Controls.Testing.TestStepQueue




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class TestStepQueue
  {
    private StepCollection _Steps = new StepCollection();
    private int CurrentIndex = -1;
    private int TipIndex = -1;

    public StepCollection Steps => this._Steps;

    public bool AreStepsRemaining => this.TipIndex < this.Steps.Count;

    public bool CurrentStepIsTip => this.CurrentIndex == this.TipIndex;

    public int FailureCount
    {
      get
      {
        int failureCount = 0;
        foreach (TestPlanStep step in (CollectionBase) this.Steps)
        {
          if (step.HasRun && !step.Passed)
            ++failureCount;
        }
        return failureCount;
      }
    }

    public int StepIndex => this.CurrentIndex;

    public int InteractiveStepIndex
    {
      get
      {
        int interactiveStepIndex = 0;
        for (int index = 0; index <= this.CurrentIndex; ++index)
        {
          if (this.Steps[index] is InteractiveStep)
            ++interactiveStepIndex;
        }
        return interactiveStepIndex;
      }
    }

    public void Clear()
    {
      this.Steps.Clear();
      this.TipIndex = -1;
      this.CurrentIndex = -1;
    }

    public TestPlanStep Peek() => this.CurrentIndex < 0 || this.CurrentIndex >= this.Steps.Count ? (TestPlanStep) null : (TestPlanStep) this.Steps[this.CurrentIndex];

    public void GoForward()
    {
      ++this.CurrentIndex;
      bool flag = this.Steps[this.CurrentIndex] is TestPlanStep && !((TestPlanStep) this.Steps[this.CurrentIndex]).Passed;
      while (this.CurrentIndex != this.TipIndex && !(this.Steps[this.CurrentIndex] is InteractiveStep) && !flag)
        ++this.CurrentIndex;
    }

    public void GoBack()
    {
      --this.CurrentIndex;
      bool flag = this.Steps[this.CurrentIndex] is TestPlanStep && !((TestPlanStep) this.Steps[this.CurrentIndex]).Passed;
      while (this.CurrentIndex >= 0 && !(this.Steps[this.CurrentIndex] is InteractiveStep) && !flag)
        --this.CurrentIndex;
      if (this.CurrentIndex >= 0)
        return;
      this.CurrentIndex = 0;
    }

    public void JumpTo(TestPlanStep step) => this.CurrentIndex = this.Steps.IndexOf((StepEntry) step);

    public bool AdvanceTip()
    {
      ++this.TipIndex;
      this.CurrentIndex = this.TipIndex;
      return this.AreStepsRemaining;
    }

    public void Enqueue(StepEntry step)
    {
      if (step is TestSection)
      {
        foreach (StepEntry step1 in (CollectionBase) ((TestSection) step).Steps)
          this.Enqueue(step1);
      }
      else
        this.Steps.Add(step);
    }
  }
}
