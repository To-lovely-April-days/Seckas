
// Type: Sagian.Controls.ValidationErrorCollection




using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ValidationErrorCollection : CollectionBase
  {
    public ValidationError this[int index] => (ValidationError) this.List[index];

    public int CountErrorTypes
    {
      get
      {
        int countErrorTypes = 0;
        foreach (ValidationError validationError in (CollectionBase) this)
        {
          if (validationError.ErrorType == ValidationErrorType.Error)
            ++countErrorTypes;
        }
        return countErrorTypes;
      }
    }

    public int CountWarningTypes
    {
      get
      {
        int countWarningTypes = 0;
        foreach (ValidationError validationError in (CollectionBase) this)
        {
          if (validationError.ErrorType == ValidationErrorType.Warning)
            ++countWarningTypes;
        }
        return countWarningTypes;
      }
    }

    public int CountInformationTypes
    {
      get
      {
        int informationTypes = 0;
        foreach (ValidationError validationError in (CollectionBase) this)
        {
          if (validationError.ErrorType == ValidationErrorType.Information)
            ++informationTypes;
        }
        return informationTypes;
      }
    }

    public int Add(ValidationError error) => this.List.Add((object) error);

    public void AddRange(ValidationErrorCollection range)
    {
      foreach (ValidationError error in (CollectionBase) range)
        this.Add(error);
    }

    public void AddRange(ValidationError[] range)
    {
      foreach (ValidationError error in range)
        this.Add(error);
    }

    public void Remove(ValidationError error) => this.List.Remove((object) error);

    public event ValidationErrorEventHandler ErrorAdded;

    public event ValidationErrorEventHandler ErrorRemoved;

    public event EventHandler ErrorsCleared;

    public event EventHandler ErrorsClearing;

    protected override void OnClear()
    {
      if (this.ErrorsClearing != null)
        this.ErrorsClearing((object) this, EventArgs.Empty);
      base.OnClear();
    }

    protected override void OnClearComplete()
    {
      if (this.ErrorsCleared != null)
        this.ErrorsCleared((object) this, EventArgs.Empty);
      base.OnClearComplete();
    }

    protected override void OnInsertComplete(int index, object value)
    {
      if (this.ErrorAdded != null)
        this.ErrorAdded((object) this, new ValidationErrorEventArgs((ValidationError) value));
      base.OnInsertComplete(index, value);
    }

    protected override void OnRemoveComplete(int index, object value)
    {
      if (this.ErrorRemoved != null)
        this.ErrorRemoved((object) this, new ValidationErrorEventArgs((ValidationError) value));
      base.OnRemoveComplete(index, value);
    }

    protected override void OnValidate(object value)
    {
      if (!(value is ValidationError))
        throw new Exception("ValidationErrorCollection can only contain objects of type ValidationError");
      base.OnValidate(value);
    }
  }
}
