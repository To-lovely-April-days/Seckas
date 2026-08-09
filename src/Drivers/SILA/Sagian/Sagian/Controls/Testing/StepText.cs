
// Type: Sagian.Controls.Testing.StepText




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Reflection;
using System.Text;
using System.Xml;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  [Serializable]
  public class StepText
  {
    private StepText.ElementList _Elements = new StepText.ElementList();

    public StepText.ElementList Elements => this._Elements;

    public virtual string GetRtf() => this.Elements.GetRtf();

    public virtual string GetPlainText() => this.Elements.GetPlainText();

    public virtual void PreProcess(TestingWizard wizard, TestingWizardPlan plan, TestPlanStep step) => this.Elements.PreProcess(wizard, plan, step);

    public virtual void Initialize(TestingWizard wizard, TestingScript script) => this.Elements.Initialize(wizard, script);

    public static StepText Parse(XmlElement elem)
    {
      StepText stepText = new StepText();
      foreach (XmlNode childNode in elem.ChildNodes)
        stepText.Elements.Add(StepText.ParseChild(childNode));
      return stepText;
    }

    private static StepText.Element ParseChild(XmlNode node)
    {
      switch (node)
      {
        case XmlText _:
          return (StepText.Element) new StepText.Atom(node.InnerText);
        case XmlElement _:
          XmlElement xmlElement = (XmlElement) node;
          if (TestingWizardXML.ElementNameIs(xmlElement, "paragraph"))
            return (StepText.Element) StepText.ParseNestedElement((StepText.NestedElement) new StepText.Paragraph(), xmlElement);
          if (TestingWizardXML.ElementNameIs(xmlElement, "strong"))
            return (StepText.Element) StepText.ParseNestedElement((StepText.NestedElement) new StepText.BoldElement(), xmlElement);
          if (TestingWizardXML.ElementNameIs(xmlElement, "italic"))
            return (StepText.Element) StepText.ParseNestedElement((StepText.NestedElement) new StepText.ItalicElement(), xmlElement);
          if (TestingWizardXML.ElementNameIs(xmlElement, "preformatted"))
            return (StepText.Element) new StepText.Preformatted(xmlElement.InnerText);
          if (TestingWizardXML.ElementNameIs(xmlElement, "list"))
            return (StepText.Element) StepText.ParseList(xmlElement);
          if (TestingWizardXML.ElementNameIs(xmlElement, "eval"))
            return (StepText.Element) StepText.ParseEval(xmlElement);
          break;
      }
      return (StepText.Element) new StepText.Atom(node.InnerText);
    }

    private static StepText.NestedElement ParseNestedElement(
      StepText.NestedElement elem,
      XmlElement xml)
    {
      foreach (XmlNode childNode in xml.ChildNodes)
        elem.Children.Add(StepText.ParseChild(childNode));
      return elem;
    }

    private static StepText.UnorderedList ParseList(XmlElement list)
    {
      StepText.UnorderedList list1 = new StepText.UnorderedList();
      foreach (XmlNode childNode in list.ChildNodes)
      {
        if (childNode is XmlElement)
        {
          if (TestingWizardXML.ElementNameIs((XmlElement) childNode, "item"))
            list1.Items.Add((StepText.Element) StepText.ParseNestedElement(new StepText.NestedElement(), (XmlElement) childNode));
        }
      }
      return list1;
    }

    private static StepText.EvalElement ParseEval(XmlElement xml) => new StepText.EvalElement(xml.InnerText);

    [Serializable]
    public abstract class Element
    {
      public abstract string GetRtf();

      public abstract string GetPlainText();

      public virtual void PreProcess(
        TestingWizard wizard,
        TestingWizardPlan plan,
        TestPlanStep step)
      {
      }

      public virtual void Initialize(TestingWizard wizard, TestingScript script)
      {
      }

      protected static string DoubleSlashes(string s)
      {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (char ch in s)
        {
          if (ch == '\\')
            stringBuilder.Append("\\\\");
          else
            stringBuilder.Append(ch);
        }
        return stringBuilder.ToString();
      }
    }

    [Serializable]
    public class Atom : StepText.Element
    {
      private string _Text = string.Empty;

      public string Text
      {
        get => this._Text;
        set => this._Text = value;
      }

      public Atom()
      {
      }

      public Atom(string t) => this.Text = t;

      protected static string NormalizeToRtf(string text) => StepText.Element.DoubleSlashes(StepText.Atom.NormalizeToPlainText(text));

      protected static string NormalizeToPlainText(string text)
      {
        text = text.Replace("\n", " ");
        text = text.Replace("\r", "");
        text = text.Replace("\t", " ");
        int length;
        do
        {
          length = text.Length;
          text = text.Replace("  ", " ");
        }
        while (text.Length != length);
        return text;
      }

      public override string GetRtf() => StepText.Atom.NormalizeToRtf(this.Text);

      public override string GetPlainText() => StepText.Atom.NormalizeToPlainText(this.Text);
    }

    [Serializable]
    public class NestedElement : StepText.Element
    {
      private StepText.ElementList _Children = new StepText.ElementList();

      public StepText.ElementList Children => this._Children;

      public override string GetRtf() => this.Children.GetRtf();

      public override string GetPlainText() => this.Children.GetPlainText();

      public override void Initialize(TestingWizard wizard, TestingScript script)
      {
        base.Initialize(wizard, script);
        this.Children.Initialize(wizard, script);
      }

      public override void PreProcess(
        TestingWizard wizard,
        TestingWizardPlan plan,
        TestPlanStep step)
      {
        base.PreProcess(wizard, plan, step);
        this.Children.PreProcess(wizard, plan, step);
      }
    }

    [Serializable]
    public class ElementList : CollectionBase
    {
      public StepText.Element this[int index]
      {
        get => (StepText.Element) this.List[index];
        set => this.List[index] = (object) value;
      }

      public void Add(StepText.Element elem) => this.List.Add((object) elem);

      public virtual string GetRtf()
      {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (StepText.Element element in (CollectionBase) this)
          stringBuilder.Append(element.GetRtf() + "\r\n");
        return stringBuilder.ToString();
      }

      public virtual string GetPlainText()
      {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (StepText.Element element in (CollectionBase) this)
          stringBuilder.Append(element.GetPlainText());
        return stringBuilder.ToString();
      }

      public virtual void Initialize(TestingWizard wizard, TestingScript script)
      {
        foreach (StepText.Element element in (CollectionBase) this)
          element.Initialize(wizard, script);
      }

      public virtual void PreProcess(
        TestingWizard wizard,
        TestingWizardPlan plan,
        TestPlanStep step)
      {
        foreach (StepText.Element element in (CollectionBase) this)
          element.PreProcess(wizard, plan, step);
      }
    }

    [Serializable]
    public class UnorderedList : StepText.Element
    {
      private StepText.ElementList _Items = new StepText.ElementList();

      public StepText.ElementList Items => this._Items;

      public override string GetRtf()
      {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.Append("\\par\\par\r\n");
        stringBuilder.Append("\\pard{\\pntext\\f1\\'B7\\tab}{\\*\\pn\\pnlvlblt\\pnf1\\pnindent0{\\pntxtb\\'B7}}\\fi-720\\li720\r\n");
        int index = 1;
        foreach (StepText.Element element in (CollectionBase) this.Items)
        {
          string str = this.FormatListItem(element, index);
          stringBuilder.Append("{\\pntext\\f1\\'B7\\tab}" + str + "\\par\r\n");
          ++index;
        }
        stringBuilder.Append("\\pard\r\n");
        stringBuilder.Append("\\par\r\n");
        return stringBuilder.ToString();
      }

      public override string GetPlainText() => this.Items.GetPlainText();

      protected virtual string FormatListItem(StepText.Element element, int index) => element.GetRtf();

      public override void Initialize(TestingWizard wizard, TestingScript script)
      {
        base.Initialize(wizard, script);
        this.Items.Initialize(wizard, script);
      }

      public override void PreProcess(
        TestingWizard wizard,
        TestingWizardPlan plan,
        TestPlanStep step)
      {
        base.PreProcess(wizard, plan, step);
        this.Items.PreProcess(wizard, plan, step);
      }
    }

    [Serializable]
    public class OrderedList : StepText.UnorderedList
    {
      protected override string FormatListItem(StepText.Element element, int index) => string.Format("{0}) {1}", (object) index, (object) element.GetRtf());
    }

    [Serializable]
    public class BoldElement : StepText.NestedElement
    {
      public override string GetRtf() => string.Format("\\b {0} \\b0 ", (object) base.GetRtf());
    }

    [Serializable]
    public class ItalicElement : StepText.NestedElement
    {
      public override string GetRtf() => string.Format("\\i {0} \\i0 ", (object) base.GetRtf());
    }

    [Serializable]
    public class Paragraph : StepText.NestedElement
    {
      public override string GetRtf()
      {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.Append("\\par\r\n");
        stringBuilder.Append(base.GetRtf());
        return stringBuilder.ToString();
      }
    }

    [Serializable]
    public class Preformatted : StepText.Element
    {
      private string _Text;

      public string Text => this._Text;

      public Preformatted(string t) => this._Text = t;

      public override string GetRtf() => StepText.Element.DoubleSlashes(this.Text);

      public override string GetPlainText() => this.Text;
    }

    [Serializable]
    public class EvalElement : StepText.Atom
    {
      public readonly string Code;
      private string _FunctionName = string.Empty;

      public string FunctionName
      {
        get => this._FunctionName;
        set => this._FunctionName = value;
      }

      public EvalElement(string code) => this.Code = code;

      public override void PreProcess(
        TestingWizard wizard,
        TestingWizardPlan plan,
        TestPlanStep step)
      {
        base.PreProcess(wizard, plan, step);
        object scriptObject = wizard.GetScriptObject();
        MethodInfo method = scriptObject.GetType().GetMethod(this.FunctionName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        try
        {
          object obj = method.Invoke(scriptObject, new object[0]);
          this.Text = obj == null ? string.Empty : obj.ToString();
        }
        catch (Exception ex)
        {
          this.Text = string.Empty;
        }
      }

      public override void Initialize(TestingWizard wizard, TestingScript script)
      {
        base.Initialize(wizard, script);
        this.FunctionName = script.AddInlineExpression(this.Code);
      }
    }
  }
}
