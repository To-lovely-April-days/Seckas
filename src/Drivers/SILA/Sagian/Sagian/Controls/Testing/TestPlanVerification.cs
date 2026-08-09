
// Type: Sagian.Controls.Testing.TestPlanVerification




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestPlanVerification
  {
    private TestingErrorCollection _Errors = new TestingErrorCollection();

    public TestingErrorCollection Errors => this._Errors;

    public event FileCheckEventHandler CheckFile;

    public event FileCheckEventHandler FileCheckFailed;

    public event FileCheckEventHandler FileCheckPassed;

    protected virtual void OnCheckFile(FileCheckEventArgs e)
    {
      if (this.CheckFile == null)
        return;
      this.CheckFile((object) this, e);
    }

    protected virtual void OnFileCheckFailed(FileCheckEventArgs e)
    {
      if (this.FileCheckFailed == null)
        return;
      this.FileCheckFailed((object) this, e);
    }

    protected virtual void OnFileCheckPassed(FileCheckEventArgs e)
    {
      if (this.FileCheckPassed == null)
        return;
      this.FileCheckPassed((object) this, e);
    }

    public void Run(string directory, string matchFilenames, bool recurseSubDirectories)
    {
      foreach (string file in Directory.GetFiles(directory, matchFilenames))
        this.Run(file);
      if (!recurseSubDirectories)
        return;
      foreach (string directory1 in Directory.GetDirectories(directory))
        this.Run(directory1, matchFilenames, recurseSubDirectories);
    }

    public void Run(string file)
    {
      this.OnCheckFile(new FileCheckEventArgs(file));
      try
      {
        XmlDocument xml = new XmlDocument();
        xml.Load(file);
        TestingWizardPlan plan = new TestingWizardXML(xml, file).Parse();
        TestingWizard testingWizard = new TestingWizard(plan);
        object[] objArray = new object[plan.Context.Parameters.Count];
        for (int index = 0; index < objArray.Length; ++index)
          objArray[index] = (object) null;
        TestingErrorCollection errors = new TestingErrorCollection();
        if (!testingWizard.InitializeContext(errors, objArray))
        {
          foreach (TestingError testingError in (CollectionBase) errors)
            this.Errors.Add(new TestingError(string.Format("{0}:  {1}", (object) file, (object) testingError.Text)));
          this.OnFileCheckFailed(new FileCheckEventArgs(file));
        }
        else
          this.OnFileCheckPassed(new FileCheckEventArgs(file));
      }
      catch (Exception ex)
      {
        this.Errors.Add(new TestingError(string.Format("{0}:  {1}", (object) file, (object) ex.Message)));
        this.OnFileCheckFailed(new FileCheckEventArgs(file));
      }
    }
  }
}
