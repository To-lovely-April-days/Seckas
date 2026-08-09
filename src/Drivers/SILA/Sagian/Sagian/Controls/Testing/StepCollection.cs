
// Type: Sagian.Controls.Testing.StepCollection




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class StepCollection : CollectionBase
  {
    public StepEntry this[int index]
    {
      get => (StepEntry) this.List[index];
      set => this.List[index] = (object) value;
    }

    public int InteractiveStepCount
    {
      get
      {
        int interactiveStepCount = 0;
        foreach (StepEntry stepEntry in (CollectionBase) this)
        {
          if (stepEntry is InteractiveStep)
            ++interactiveStepCount;
        }
        return interactiveStepCount;
      }
    }

    public int Add(StepEntry step) => this.List.Add((object) step);

    public void Remove(StepEntry step) => this.List.Remove((object) step);

    public void AddRange(params StepEntry[] args)
    {
      foreach (StepEntry step in args)
        this.Add(step);
    }

    public void AddRange(StepCollection coll)
    {
      foreach (StepEntry step in (CollectionBase) coll)
        this.Add(step);
    }

    public int IndexOf(StepEntry step) => this.List.IndexOf((object) step);

    public StepCollection GetFlatList()
    {
      StepCollection steps = new StepCollection();
      this.GetFlatList(steps);
      return steps;
    }

    private void GetFlatList(StepCollection steps)
    {
      foreach (StepEntry step in (CollectionBase) this)
      {
        if (step is TestSection)
          ((TestSection) step).Steps.GetFlatList(steps);
        else
          steps.Add(step);
      }
    }

    protected override void OnValidate(object value)
    {
      if (!(value is StepEntry))
        throw new ArgumentException("StepCollection must contain StepEntry-derived objects");
      base.OnValidate(value);
    }
  }
}
