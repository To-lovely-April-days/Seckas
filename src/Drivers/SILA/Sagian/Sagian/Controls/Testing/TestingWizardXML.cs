
// Type: Sagian.Controls.Testing.TestingWizardXML




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Xml;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestingWizardXML
  {
    private XmlDocument _Document;
    private string OriginalFilename = string.Empty;
    private StepEntry PreviousStep = (StepEntry) null;

    public XmlDocument Document => this._Document;

    public TestingWizardXML(XmlDocument xml, string filename)
    {
      this._Document = xml;
      this.OriginalFilename = filename;
    }

    public static TestingWizardXML LoadFromFile(string filename)
    {
      XmlDocument xml = new XmlDocument();
      xml.Load(filename);
      return new TestingWizardXML(xml, filename);
    }

    public TestingWizardPlan Parse()
    {
      TestingWizardPlan plan = new TestingWizardPlan();
      XmlElement documentElement = this.Document.DocumentElement;
      XmlElement element = documentElement["doc-info"];
      plan.PlanInfo.Author = element != null ? XMLUtilities.ParseString(element, "author") : throw new InvalidXMLPlanException("XML is missing required <doc-info> section", new object[0]);
      plan.PlanInfo.AuthorEmail = XMLUtilities.ParseString(element, "email");
      plan.PlanInfo.Title = XMLUtilities.ParseString(element, "protocol-title");
      plan.PlanInfo.Description = XMLUtilities.ParseString(documentElement, "overview");
      plan.PlanInfo.LoadedFrom = this.OriginalFilename;
      XmlElement categories = element["categories"];
      if (categories != null)
        this.ParseCategories(plan, categories);
      XmlElement context = documentElement["context"];
      if (context != null)
        this.ParseContext(plan, context);
      XmlElement xmlElement = documentElement["test-tasks"];
      if (xmlElement == null)
        throw new InvalidXMLPlanException("XML is missing required <test-tasks> collection", new object[0]);
      StepText testInstructions = (StepText) null;
      XmlElement steps = xmlElement;
      if (documentElement["test-tasks-ex"] != null)
      {
        steps = documentElement["test-tasks-ex"];
      }
      else
      {
        XmlElement setup = documentElement["setup-steps"];
        if (setup != null)
          this.ParseSetup(plan, setup, ref testInstructions);
      }
      this.ParseSteps(plan, steps, ref testInstructions);
      plan.TestInstructions = testInstructions;
      return plan;
    }

    public void ParseCategories(TestingWizardPlan plan, XmlElement categories)
    {
      foreach (XmlNode childNode in categories.ChildNodes)
      {
        if (childNode is XmlElement && childNode.Name == "category")
          plan.PlanInfo.Categories.Add(childNode.InnerText);
      }
    }

    public void ParseContext(TestingWizardPlan plan, XmlElement context)
    {
      plan.Context.Header = XMLUtilities.ParseString(context, "header");
      XmlElement xmlElement1 = context["assemblies"];
      if (xmlElement1 != null)
      {
        foreach (XmlNode node in (XmlNode) xmlElement1)
        {
          if (node is XmlElement)
          {
            if (node.Name != "assembly")
              throw new InvalidXMLPlanException(node, "Expected <assembly> element here", new object[0]);
            if (!plan.Context.Assemblies.Contains(node.InnerText))
              plan.Context.Assemblies.Add(node.InnerText);
          }
        }
      }
      XmlElement xmlElement2 = context["parameters"];
      if (xmlElement2 != null)
      {
        foreach (XmlNode node in (XmlNode) xmlElement2)
        {
          if (node is XmlElement)
          {
            string name = !(node.Name != "parameter") ? XMLUtilities.ParseAttribute(node, "name", string.Empty) : throw new InvalidXMLPlanException(node, "Expected <parameter> element here", new object[0]);
            string attribute = XMLUtilities.ParseAttribute(node, "type", string.Empty);
            if (name == string.Empty || attribute == string.Empty)
              throw new InvalidXMLPlanException(node, "<parameter> node must contain 'name' and 'type' attributes", new object[0]);
            plan.Context.Parameters.Add(new ParameterInfo(name, attribute));
          }
        }
      }
      XmlElement xmlElement3 = context["code"];
      if (xmlElement3 == null)
        return;
      plan.Context.ExtraCode = xmlElement3.InnerText;
    }

    public void ParseSetup(TestingWizardPlan plan, XmlElement setup, ref StepText testInstructions)
    {
      foreach (XmlNode childNode in setup.ChildNodes)
      {
        if (childNode is XmlElement)
          plan.Setup.AddRange(this.ParseStep(plan, (XmlElement) childNode, true, ref testInstructions));
      }
    }

    public void ParseSteps(TestingWizardPlan plan, XmlElement steps, ref StepText testInstructions)
    {
      foreach (XmlNode childNode in steps.ChildNodes)
      {
        if (childNode is XmlElement)
          plan.Steps.AddRange(this.ParseStep(plan, (XmlElement) childNode, true, ref testInstructions));
      }
    }

    public StepEntry[] ParseStep(
      TestingWizardPlan plan,
      XmlElement child,
      bool allowInteractiveSteps,
      ref StepText testInstructions)
    {
      if (child.Name == "test-task" || child.Name == "setup-step" || child.Name == "test-instructions" || child.Name == "instructions")
      {
        if (!allowInteractiveSteps)
          throw new InvalidXMLPlanException((XmlNode) child, "<test-task> or <setup-step> isn't allowed here", new object[0]);
        InteractiveStep interactiveStep = new InteractiveStep();
        interactiveStep.Text = child.InnerText.Trim();
        interactiveStep.FormattedContent = StepText.Parse(child);
        if (child.HasAttribute("Description"))
          interactiveStep.StepDescription = child.GetAttribute("Description");
        foreach (XmlNode childNode in child.ChildNodes)
        {
          if (childNode is XmlElement && childNode.Name == "verify")
            interactiveStep.VerifyList.Add(new VerifyItem()
            {
              FormattedText = StepText.Parse((XmlElement) childNode)
            });
        }
        if (child.Name == "test-instructions")
          testInstructions = testInstructions != null ? (StepText) null : interactiveStep.FormattedContent;
        if (!(interactiveStep.Text.Trim() != string.Empty) && interactiveStep.VerifyList.Count <= 0)
          return new StepEntry[0];
        this.PreviousStep = (StepEntry) interactiveStep;
        return new StepEntry[1]
        {
          (StepEntry) interactiveStep
        };
      }
      if (child.Name == "verify")
      {
        bool flag = false;
        InteractiveStep interactiveStep;
        if (this.PreviousStep is InteractiveStep)
        {
          interactiveStep = (InteractiveStep) this.PreviousStep;
        }
        else
        {
          interactiveStep = new InteractiveStep();
          flag = true;
        }
        interactiveStep.VerifyList.Add(new VerifyItem()
        {
          FormattedText = StepText.Parse(child)
        });
        if (child.HasAttribute("Description"))
          interactiveStep.StepDescription = child.GetAttribute("Description");
        this.PreviousStep = (StepEntry) interactiveStep;
        if (!flag)
          return new StepEntry[0];
        return new StepEntry[1]
        {
          (StepEntry) interactiveStep
        };
      }
      if (child.Name == "log")
        return new StepEntry[1]
        {
          (StepEntry) new LogStep()
          {
            Expression = new StepText.EvalElement(child.InnerText)
          }
        };
      if (child.Name == "code")
      {
        CodeStep step = new CodeStep();
        step.Code = child.InnerText.Trim();
        if (child.HasAttribute("DoNotBlock"))
          step.DoNotBlock = bool.Parse(child.GetAttribute("DoNotBlock"));
        if (child.HasAttribute("AbortOnFailure"))
          step.AbortOnFailure = bool.Parse(child.GetAttribute("AbortOnFailure"));
        if (child.HasAttribute("ShowProgress"))
          step.ShowProgress = bool.Parse(child.GetAttribute("ShowProgress"));
        if (child.HasAttribute("Description"))
          step.StepDescription = child.GetAttribute("Description");
        else
          step.StepDescription = TestingWizardXML.MakeStepDescription(step);
        return new StepEntry[1]{ (StepEntry) step };
      }
      if (child.Name == "assert")
      {
        AssertStep step = new AssertStep();
        step.Code = child.InnerText.Trim();
        if (child.HasAttribute("AbortOnFailure"))
          step.AbortOnFailure = bool.Parse(child.GetAttribute("AbortOnFailure"));
        if (child.HasAttribute("ShowProgress"))
          step.ShowProgress = bool.Parse(child.GetAttribute("ShowProgress"));
        if (child.HasAttribute("Description"))
          step.StepDescription = child.GetAttribute("Description");
        else
          step.StepDescription = TestingWizardXML.MakeStepDescription((CodeStep) step);
        return new StepEntry[1]{ (StepEntry) step };
      }
      if (child.Name == "test-section")
      {
        TestSection testSection = new TestSection();
        testSection.SectionName = this.GetElementText(child, "title", "Section");
        foreach (XmlNode childNode in child.ChildNodes)
        {
          if (childNode is XmlElement)
            testSection.Steps.AddRange(this.ParseStep(plan, (XmlElement) childNode, allowInteractiveSteps, ref testInstructions));
        }
        testSection.AssignOwner();
        return new StepEntry[1]{ (StepEntry) testSection };
      }
      if (child.Name == "title")
        return new StepEntry[0];
      throw new InvalidXMLPlanException((XmlNode) child, "<{0}> node is not valid here", new object[1]
      {
        (object) child.Name
      });
    }

    public static string MakeStepDescription(CodeStep step)
    {
      int length = step.Code.IndexOfAny(new char[2]
      {
        '\n',
        '\r'
      });
      return length < 0 ? step.Code : string.Format("{0} ...", (object) step.Code.Substring(0, length));
    }

    public string GetElementText(XmlElement elem, string name, string defaultValue)
    {
      XmlElement xmlElement = elem[name];
      return xmlElement == null ? defaultValue : xmlElement.InnerText;
    }

    public static string[] KnownStepElementNames => new string[9]
    {
      "test-section",
      "test-task",
      "setup-step",
      "test-instructions",
      "instructions",
      "verify",
      "assert",
      "log",
      "code"
    };

    public void SaveResults(TestingWizardPlan plan, TimeSpan executionTime)
    {
      XmlElement documentElement = this.Document.DocumentElement;
      this.SetOrCreateElement(this.GetOrCreateElement(documentElement, "doc-info"), "time", Math.Round(executionTime.TotalMinutes).ToString());
      XmlElement element1 = this.GetOrCreateElement(documentElement, "setup-steps");
      this.ExportSteps(plan, plan.Setup, element1);
      if (documentElement["test-tasks-ex"] != null)
      {
        if (documentElement["test-tasks"] != null)
          documentElement.RemoveChild((XmlNode) documentElement["test-tasks"]);
        documentElement.AppendChild((XmlNode) TestingWizardXML.CopyElementToName(documentElement["test-tasks-ex"], "test-tasks"));
        documentElement.RemoveChild((XmlNode) documentElement["test-tasks-ex"]);
      }
      XmlElement element2 = this.GetOrCreateElement(documentElement, "test-tasks");
      this.ExportSteps(plan, plan.Steps, element2);
    }

    public static XmlElement CopyElementToName(XmlElement element, string tagName)
    {
      XmlElement element1 = element.OwnerDocument.CreateElement(tagName);
      for (int i = 0; i < element.Attributes.Count; ++i)
        element1.SetAttributeNode((XmlAttribute) element.Attributes[i].CloneNode(true));
      for (int i = 0; i < element.ChildNodes.Count; ++i)
        element1.AppendChild(element.ChildNodes[i].CloneNode(true));
      return element1;
    }

    public static bool ElementNameIs(XmlElement elem, params string[] names)
    {
      foreach (string name in names)
      {
        if (string.Compare(elem.LocalName, name, true) == 0)
          return true;
      }
      return false;
    }

    public bool VerifyTargetIsUnchanged(XmlElement elem, StepEntry entry)
    {
      switch (entry)
      {
        case TestSection _:
          return TestingWizardXML.ElementNameIs(elem, "test-section");
        case InteractiveStep _:
          return TestingWizardXML.ElementNameIs(elem, "test-task", "setup-step", "test-instructions", "instructions", "verify");
        case AssertStep _:
          return TestingWizardXML.ElementNameIs(elem, "assert");
        case CodeStep _:
          return TestingWizardXML.ElementNameIs(elem, "code");
        case LogStep _:
          return TestingWizardXML.ElementNameIs(elem, "log");
        default:
          return false;
      }
    }

    private static bool IsTestTask(XmlElement elem) => TestingWizardXML.ElementNameIs(elem, "verify", "test-task", "setup-step", "test-instructions", "instructions");

    public XmlElement FindStepEntry(
      XmlElement parent,
      StepCollection steps,
      StepEntry entry)
    {
      int num1 = steps.IndexOf(entry);
      int num2 = 0;
      bool flag = false;
      foreach (XmlNode childNode in parent.ChildNodes)
      {
        if (childNode is XmlElement elem && TestingWizardXML.ElementNameIs(elem, TestingWizardXML.KnownStepElementNames) && (!TestingWizardXML.IsTestTask(elem) || !(elem.InnerText.Trim() == string.Empty)))
        {
          if (!TestingWizardXML.ElementNameIs(elem, "verify") || !flag)
          {
            flag = TestingWizardXML.IsTestTask(elem);
            if (num2 == num1)
              return this.VerifyTargetIsUnchanged(elem, entry) ? elem : throw new InvalidXMLPlanException("The source XML file has changed since the plan was loaded", new object[0]);
            ++num2;
          }
        }
      }
      return (XmlElement) null;
    }

    public void ExportSteps(TestingWizardPlan plan, StepCollection steps, XmlElement exportTo)
    {
      foreach (StepEntry step in (CollectionBase) steps)
      {
        XmlElement stepEntry = this.FindStepEntry(exportTo, steps, step);
        if (step is TestPlanStep)
          this.ExportStep((TestPlanStep) step, stepEntry);
        else if (step is TestSection)
        {
          TestSection testSection = (TestSection) step;
          this.ExportSteps(plan, testSection.Steps, stepEntry);
        }
      }
    }

    public void ExportStep(TestPlanStep step, XmlElement element)
    {
      if (step is LogStep)
        element.InnerText = ((LogStep) step).Expression.Text;
      if (step is InteractiveStep)
        this.ExportVerifyList((InteractiveStep) step, element);
      if (step.Comment != string.Empty)
      {
        element.AppendChild((XmlNode) this.CreateLineBreak());
        element.AppendChild((XmlNode) this.CreateElement("strong", "Comment:"));
        element.AppendChild((XmlNode) this.CreateLineBreak());
        element.AppendChild((XmlNode) this.CreateElement("strong", step.Comment));
      }
      if (!step.HasRun)
        return;
      element.Attributes.Append(this.CreateAttribute("passed", step.Passed ? "true" : "false"));
    }

    private void ExportVerifyList(InteractiveStep step, XmlElement element)
    {
      if (step.VerifyList.Count <= 0)
        return;
      XmlElement xmlElement = string.Compare(element.Name, "verify", true) == 0 ? element : element.NextSibling as XmlElement;
      foreach (VerifyItem verify in (CollectionBase) step.VerifyList)
      {
        if (xmlElement != null && string.Compare(xmlElement.Name, "verify", true) == 0)
        {
          xmlElement.Attributes.Append(this.CreateAttribute("passed", verify.Finished ? "true" : "false"));
          xmlElement = xmlElement.NextSibling as XmlElement;
        }
      }
    }

    public XmlElement CreateLineBreak() => this.Document.CreateElement("paragraph");

    public XmlText CreateText(string value) => this.Document.CreateTextNode(value);

    public XmlAttribute CreateAttribute(string name, string value)
    {
      XmlAttribute attribute = this.Document.CreateAttribute(name);
      attribute.Value = value;
      return attribute;
    }

    public XmlElement CreateElement(string name, string text)
    {
      XmlElement element = this.Document.CreateElement(name);
      element.InnerText = text;
      return element;
    }

    public XmlElement GetOrCreateElement(XmlElement parent, string name)
    {
      XmlElement element = parent[name];
      if (element == null)
      {
        element = this.Document.CreateElement(name);
        parent.AppendChild((XmlNode) element);
      }
      return element;
    }

    public XmlElement SetOrCreateElement(XmlElement parent, string name, string text)
    {
      XmlElement element = parent[name];
      if (element == null)
      {
        element = this.CreateElement(name, text);
        parent.AppendChild((XmlNode) element);
      }
      else
        element.InnerText = text;
      return element;
    }
  }
}
