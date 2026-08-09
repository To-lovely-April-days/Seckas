
using Sagian.DataStructures;
using Sagian.IO;
using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Xml;

namespace Sagian.TestingFramework.ConsoleTester
{
  [Owner("Jason Parkhurst")]
  [Tested(false)]
  internal class ConsoleTesterClass : MarshalByRefObject
  {
    private const string Usage_Message = "\r\nConsoleTester: Tests assemblies using the Sagian Testing Framework \r\n\r\nUsage: SC RunTests <options> <file masks and directories>\r\n\r\n To include files, just give the mask (e.g., *.dll).\r\n To exclude files, give the mask prefixed by ! (e.g., !interop.*.dll)\r\n To include all of the exes and dlls in a directory, give the directory \r\n   name (e.g., .\\foo) \r\n Filters are performed in order;  so *.dll followed by !interop.*.dll gets all \r\n   dlls except those prefixed with 'interop.'.\r\n\r\n Example: SC RunTests /quiet \"c:\\foo bar\" c:\\why\\me.dll !c:\\boo\\interop.*.dll\r\n    This runs the tests in all DLLs and EXEs in c:\\foo bar, as well as those in\r\n    c:\\why\\me.dll, but it filters out all files that match interop.*.dll in \r\n    c:\\boo with very little output.\r\n\r\n Returns: 0 on success, 1 on failure or if any tests failed\r\n\r\n Options:\r\n    /pause\r\n      Waits for a carriage return before exiting\r\n\r\n    /showall\r\n      Shows successful tests individually.\r\n\r\n    /nostack\r\n      Doesn't display stack trace for failures.\r\n\r\n    /nofilter\r\n      Doesn't filter out testing framework calls from the stack trace \r\n\r\n    /silent\r\n      Displays no output whatsoever\r\n\r\n    /quiet\r\n      Displays only a summary (tests run and tests failed)\r\n\r\n    /min\r\n      Failed tests are listed only with descriptions (no stack trace or \r\n      exception text)\r\n\r\n    /noisolate\r\n      Obsolete;  this flag is now ignored as this is now the default.\r\n\r\n    /isolate\r\n      Spawn a completely new App Domain for each assembly.  \r\n    \r\n    /showskips\r\n      When you specify a directory, only those DLL and EXE files that are \r\n      valid .net assemblies are tested.  Turning this option on lists the\r\n      files that were skipped.\r\n\r\n    /class=<class name>\r\n      Runs tests only in the given class.\r\n\r\n    /function=<function name>\r\n      Runs only the tests associated with the given function.\r\n\r\n    /include=<include list>\r\n      Runs only the tests that are in the given Categories;  the list \r\n      should be comma-delimited with no spaces.  It is not case-sensitive.\r\n\r\n    /exclude=<exclude list>\r\n      Runs only the tests that are not in the given Categories;  the list \r\n      should be comma-delimited with no spaces.  It is not case-sensitive.\r\n      This parameter is ignored if the /include parameter is included.\r\n\r\n    /owner=<owner name>\r\n      Runs only tests in classes marked with a TestOwner that matches the \r\n      given name.\r\n    \r\n    /xml=<filename>\r\n      Makes an xml file with info about the tests.  It is set to use the\r\n      TestingReport.xsl transform to make HTML.\r\n\r\n    /VerboseXML\r\n      Puts a record for each successful test into the XML, instead of just\r\n      failures.\r\n\r\n    /AllowAsserts\r\n      Does not handle Debug.Assert calls.  Unless you specify this, \r\n      Debug.Assert calls get turned into exceptions.\r\n\r\n    /SoftShutdown\r\n      Does not do a hard shutdown.  When this option is not set, the process is summarily \r\n      terminated at the end of testing to avoid nasty COM/Delphi/DLL unload \r\n      order explosions.  \r\n\r\n    /NoExceptions\r\n      Skips all tests marked with [TestException];  this is to ease debugging \r\n      other tests.\r\n";
    private static bool g_bShowStackTrace;
    private static bool g_bFilterTrace;
    private static bool g_bPrintSuccesses;
    private static bool g_bVerbose;
    private static bool g_bQuiet;
    private static bool g_bSupressSkipMessages;
    private static bool g_bIncludeSuccessInXml;
    private static string g_sOwnerOnly = "";
    private static string g_sClassToTest = "";
    private static string g_sFunctionToTest = "";
    private static string g_sIncludes = "";
    private static string g_sExcludes = "";
    private static string g_XmlOutputFile = "";
    private static bool g_bUpdating;
    private static bool g_bSkipExceptions = false;
    private static int g_nFailures = 0;
    private static int g_nSuccesses = 0;
    private static Hashtable TestRecsByOwner = new Hashtable();
    private static Hashtable TestRecsByAssemblyName = new Hashtable();

    public override object InitializeLifetimeService() => (object) null;

    private static bool FindArg(string sArgToFind, string[] Args)
    {
      foreach (string strB in Args)
      {
        if (string.Compare(sArgToFind, strB, true) == 0)
          return true;
      }
      return false;
    }

    private static string FindPrefixArg(string sKey, string[] Args)
    {
      foreach (string str in Args)
      {
        if (str.ToLower().StartsWith((sKey + "=").ToLower()))
          return str.Substring(sKey.Length + 1, str.Length - sKey.Length - 1);
      }
      return "";
    }

    private static void IncFailures()
    {
      lock (typeof (ConsoleTesterClass))
        ++ConsoleTesterClass.g_nFailures;
    }

    private static int Failures
    {
      get
      {
        lock (typeof (ConsoleTesterClass))
          return ConsoleTesterClass.g_nFailures;
      }
    }

    private int InstFailures => ConsoleTesterClass.Failures;

    private static void IncSuccesses()
    {
      lock (typeof (ConsoleTesterClass))
        ++ConsoleTesterClass.g_nSuccesses;
    }

    public static int Successes
    {
      get
      {
        lock (typeof (ConsoleTesterClass))
          return ConsoleTesterClass.g_nSuccesses;
      }
    }

    public int InstSuccesses => ConsoleTesterClass.Successes;

    private static ConsoleTesterClass.TestRec GetRecordForOwner(string sOwner)
    {
      ConsoleTesterClass.TestRec recordForOwner = (ConsoleTesterClass.TestRec) ConsoleTesterClass.TestRecsByOwner[(object) sOwner];
      if (recordForOwner == null)
      {
        recordForOwner = new ConsoleTesterClass.TestRec(sOwner);
        ConsoleTesterClass.TestRecsByOwner[(object) sOwner] = (object) recordForOwner;
      }
      return recordForOwner;
    }

    private static ConsoleTesterClass.TestRec GetRecordForAssembly(
      string sAssembly)
    {
      ConsoleTesterClass.TestRec recordForAssembly = (ConsoleTesterClass.TestRec) ConsoleTesterClass.TestRecsByAssemblyName[(object) sAssembly];
      if (recordForAssembly == null)
      {
        recordForAssembly = new ConsoleTesterClass.TestRec(sAssembly);
        ConsoleTesterClass.TestRecsByAssemblyName[(object) sAssembly] = (object) recordForAssembly;
      }
      return recordForAssembly;
    }

    public static void OnTestSuccess(TestDescription Desc)
    {
      if (ConsoleTesterClass.g_XmlOutputFile != "")
      {
        ConsoleTesterClass.TestRec recordForAssembly = ConsoleTesterClass.GetRecordForAssembly(Desc.TestedType.Assembly.GetName().Name);
        ++recordForAssembly.Successes;
        recordForAssembly.SuccessDescriptions.Add((object) Desc);
        ConsoleTesterClass.TestRec recordForOwner = ConsoleTesterClass.GetRecordForOwner(ConsoleTesterClass.GetOwner(Desc));
        ++recordForOwner.Successes;
        recordForOwner.SuccessDescriptions.Add((object) Desc);
      }
      ConsoleTesterClass.StringOnTestSuccess(Desc.Description);
    }

    private static void StringOnTestSuccess(string sDesc)
    {
      ConsoleTesterClass.IncSuccesses();
      if (!ConsoleTesterClass.g_bPrintSuccesses || ConsoleTesterClass.g_bQuiet)
        return;
      Console.Write("Test succeeded: {0}\r\n", (object) sDesc);
    }

    private static string GetOwner(TestDescription desc) => OwnerAttribute.GetOwner(desc.TestedType);

    public static void OnTestFailure(TestDescription desc, Exception x)
    {
      if (ConsoleTesterClass.g_XmlOutputFile != "")
      {
        ConsoleTesterClass.TestRec.TestFailure testFailure = new ConsoleTesterClass.TestRec.TestFailure(desc, x);
        ConsoleTesterClass.TestRec recordForAssembly = ConsoleTesterClass.GetRecordForAssembly(desc.TestedType.Assembly.GetName().Name);
        recordForAssembly.Failures.Add((object) testFailure);
        ++recordForAssembly.Fails;
        ConsoleTesterClass.TestRec recordForOwner = ConsoleTesterClass.GetRecordForOwner(ConsoleTesterClass.GetOwner(desc));
        recordForOwner.Failures.Add((object) testFailure);
        ++recordForOwner.Fails;
      }
      ConsoleTesterClass.StringOnTestFailure(desc.Description, x.StackTrace, x.Message);
    }

    private static void StringOnTestFailure(
      string sDesc,
      string sStackTrace,
      string sExceptionText)
    {
      ConsoleTesterClass.IncFailures();
      if (ConsoleTesterClass.g_bQuiet)
        return;
      Console.WriteLine((!ConsoleTesterClass.g_bVerbose ? "FAILURE: " + sDesc : string.Format("FAILURE: {0}{1}{2}", (object) sDesc.Trim(), sExceptionText == "" ? (object) "" : (object) (" - Exception text: " + sExceptionText.Trim()), ConsoleTesterClass.g_bShowStackTrace ? (object) ("\r\n" + ClassTester.FilterStackTrace(sStackTrace)) : (object) "")).Trim());
    }

    private static void WriteXmlFile()
    {
      int num = ConsoleTesterClass.Successes + ConsoleTesterClass.Failures;
      XmlTextWriter xmlTextWriter = new XmlTextWriter(ConsoleTesterClass.g_XmlOutputFile, Encoding.Default);
      xmlTextWriter.Formatting = Formatting.Indented;
      xmlTextWriter.Indentation = 2;
      xmlTextWriter.IndentChar = ' ';
      xmlTextWriter.WriteStartDocument();
      xmlTextWriter.WriteRaw("<?xml-stylesheet type=\"text/xsl\" href=\"TestingReport.xsl\" ?>");
      xmlTextWriter.WriteStartElement("root");
      xmlTextWriter.WriteStartElement("SummaryInfo");
      xmlTextWriter.WriteElementString("TestsRun", num.ToString());
      xmlTextWriter.WriteElementString("TestsFailed", ConsoleTesterClass.Failures.ToString());
      xmlTextWriter.WriteStartElement("ByAssembly");
      foreach (ConsoleTesterClass.TestRec testRec in (IEnumerable) ConsoleTesterClass.TestRecsByAssemblyName.Values)
      {
        xmlTextWriter.WriteStartElement("AssemblyTest");
        xmlTextWriter.WriteAttributeString("Name", testRec.Name);
        xmlTextWriter.WriteAttributeString("Failures", testRec.Fails.ToString());
        xmlTextWriter.WriteAttributeString("Successes", testRec.Successes.ToString());
        xmlTextWriter.WriteEndElement();
      }
      xmlTextWriter.WriteEndElement();
      xmlTextWriter.WriteStartElement("ByOwner");
      foreach (ConsoleTesterClass.TestRec testRec in (IEnumerable) ConsoleTesterClass.TestRecsByOwner.Values)
      {
        xmlTextWriter.WriteStartElement("OwnerTest");
        xmlTextWriter.WriteAttributeString("Name", testRec.Name);
        xmlTextWriter.WriteAttributeString("Failures", testRec.Fails.ToString());
        xmlTextWriter.WriteAttributeString("Successes", testRec.Successes.ToString());
        xmlTextWriter.WriteEndElement();
      }
      xmlTextWriter.WriteEndElement();
      xmlTextWriter.WriteEndElement();
      xmlTextWriter.WriteStartElement("Tests");
      foreach (ConsoleTesterClass.TestRec testRec in (IEnumerable) ConsoleTesterClass.TestRecsByOwner.Values)
      {
        if (ConsoleTesterClass.g_sOwnerOnly == "" || string.Compare(testRec.Name, ConsoleTesterClass.g_sOwnerOnly, true) == 0)
        {
          foreach (ConsoleTesterClass.TestRec.TestFailure failure in testRec.Failures)
          {
            xmlTextWriter.WriteStartElement("Test");
            xmlTextWriter.WriteAttributeString("Assembly", failure.Desc.TestedType.Assembly.GetName().Name);
            xmlTextWriter.WriteAttributeString("Description", failure.Desc.Description);
            xmlTextWriter.WriteAttributeString("Error", "True");
            xmlTextWriter.WriteAttributeString("ErrorText", failure.Error.Message);
            xmlTextWriter.WriteAttributeString("StackTrace", failure.Error.StackTrace);
            xmlTextWriter.WriteAttributeString("Owner", ConsoleTesterClass.GetOwner(failure.Desc));
            xmlTextWriter.WriteEndElement();
          }
          if (ConsoleTesterClass.g_bIncludeSuccessInXml)
          {
            foreach (TestDescription successDescription in testRec.SuccessDescriptions)
            {
              xmlTextWriter.WriteStartElement("Test");
              xmlTextWriter.WriteAttributeString("Assembly", successDescription.TestedType.Assembly.GetName().Name);
              xmlTextWriter.WriteAttributeString("Description", successDescription.Description);
              xmlTextWriter.WriteAttributeString("Error", "False");
              xmlTextWriter.WriteAttributeString("ErrorText", "");
              xmlTextWriter.WriteAttributeString("StackTrace", "");
              xmlTextWriter.WriteAttributeString("Owner", ConsoleTesterClass.GetOwner(successDescription));
              xmlTextWriter.WriteEndElement();
            }
          }
        }
      }
      xmlTextWriter.WriteEndElement();
      xmlTextWriter.WriteEndElement();
      xmlTextWriter.Close();
    }

    private static bool RunTestsOnAssembly(
      string sAssemblyFile,
      string sClass,
      string sFunction,
      string sIncludes,
      string sExcludes,
      bool bUseNewAppDomain,
      bool bCanSkip,
      bool bUpdating)
    {
      try
      {
        Assembly a = (Assembly) null;
        if (bUseNewAppDomain)
          ClassTester.CheckAssemblyInIsolation(sAssemblyFile);
        else
          a = sAssemblyFile.ToLower().IndexOf("sagian.dll") < 0 ? Assembly.LoadFrom(sAssemblyFile, (Evidence) null) : Assembly.Load("sagian");
        if (!ConsoleTesterClass.g_bQuiet)
          Console.WriteLine("Testing {0}.....", (object) sAssemblyFile);
        if (bUseNewAppDomain)
          return ClassTester.RunTestsOnAssemblyInIsolation(sAssemblyFile, sClass, sFunction, sIncludes, sExcludes, new StringTestSuccessDelegate(ConsoleTesterClass.StringOnTestSuccess), new StringTestFailureDelegate(ConsoleTesterClass.StringOnTestFailure), bUpdating);
        return new ClassTester(new TestSuccessDelegate(ConsoleTesterClass.OnTestSuccess), new TestFailureDelegate(ConsoleTesterClass.OnTestFailure))
        {
          SkipExceptionTests = ConsoleTesterClass.g_bSkipExceptions
        }.RunTestsOnAssembly(a, sClass, sFunction, sIncludes, sExcludes, bUpdating, ConsoleTesterClass.g_sOwnerOnly);
      }
      catch (BadImageFormatException ex)
      {
        if (!bCanSkip)
        {
          Console.WriteLine("{0} is not a valid .net assembly file.", (object) sAssemblyFile);
          return false;
        }
        if (!ConsoleTesterClass.g_bQuiet && !ConsoleTesterClass.g_bSupressSkipMessages)
          Console.WriteLine("Skipping {0}.", (object) sAssemblyFile);
        return true;
      }
      catch (FileNotFoundException ex)
      {
        string str = Path.GetDirectoryName(sAssemblyFile);
        if (str == "")
          str = Environment.CurrentDirectory;
        Console.WriteLine("TestingFramework.dll was not found in {0}.  It must be present to run tests.", (object) str);
        return false;
      }
      catch (Exception ex)
      {
        Console.WriteLine("Unable to test {0}: {1}", (object) sAssemblyFile, (object) ex.Message);
        return false;
      }
    }

    private static bool DoTests(string[] args)
    {
      bool flag = true;
      foreach (string sAssemblyFile in SortingHelp.Sort(new ArrayList(FileUtils.GetBinariesFromMasks(args).Keys), (IComparer) null))
        flag = ConsoleTesterClass.RunTestsOnAssembly(sAssemblyFile, ConsoleTesterClass.g_sClassToTest, ConsoleTesterClass.g_sFunctionToTest, ConsoleTesterClass.g_sIncludes, ConsoleTesterClass.g_sExcludes, false, true, ConsoleTesterClass.g_bUpdating) && flag;
      return flag;
    }

    private static void HookAsserts()
    {
      Debug.Listeners.Clear();
      Debug.Listeners.Add((TraceListener) new AssertHandler());
    }

    [STAThread]
    private static int ConsoleMain(string[] args)
    {
      int exitCode = ConsoleTesterClass.InternalMain(args);
      if (!ConsoleTesterClass.FindArg("/softshutdown", args))
        ConsoleTesterClass.TerminateProcess(Process.GetCurrentProcess().Handle, exitCode);
      return exitCode;
    }

    private static int InternalMain(string[] args)
    {
      try
      {
        if (args.Length == 0 || ConsoleTesterClass.FindArg("/?", args))
        {
          Console.WriteLine("\r\nConsoleTester: Tests assemblies using the Sagian Testing Framework \r\n\r\nUsage: SC RunTests <options> <file masks and directories>\r\n\r\n To include files, just give the mask (e.g., *.dll).\r\n To exclude files, give the mask prefixed by ! (e.g., !interop.*.dll)\r\n To include all of the exes and dlls in a directory, give the directory \r\n   name (e.g., .\\foo) \r\n Filters are performed in order;  so *.dll followed by !interop.*.dll gets all \r\n   dlls except those prefixed with 'interop.'.\r\n\r\n Example: SC RunTests /quiet \"c:\\foo bar\" c:\\why\\me.dll !c:\\boo\\interop.*.dll\r\n    This runs the tests in all DLLs and EXEs in c:\\foo bar, as well as those in\r\n    c:\\why\\me.dll, but it filters out all files that match interop.*.dll in \r\n    c:\\boo with very little output.\r\n\r\n Returns: 0 on success, 1 on failure or if any tests failed\r\n\r\n Options:\r\n    /pause\r\n      Waits for a carriage return before exiting\r\n\r\n    /showall\r\n      Shows successful tests individually.\r\n\r\n    /nostack\r\n      Doesn't display stack trace for failures.\r\n\r\n    /nofilter\r\n      Doesn't filter out testing framework calls from the stack trace \r\n\r\n    /silent\r\n      Displays no output whatsoever\r\n\r\n    /quiet\r\n      Displays only a summary (tests run and tests failed)\r\n\r\n    /min\r\n      Failed tests are listed only with descriptions (no stack trace or \r\n      exception text)\r\n\r\n    /noisolate\r\n      Obsolete;  this flag is now ignored as this is now the default.\r\n\r\n    /isolate\r\n      Spawn a completely new App Domain for each assembly.  \r\n    \r\n    /showskips\r\n      When you specify a directory, only those DLL and EXE files that are \r\n      valid .net assemblies are tested.  Turning this option on lists the\r\n      files that were skipped.\r\n\r\n    /class=<class name>\r\n      Runs tests only in the given class.\r\n\r\n    /function=<function name>\r\n      Runs only the tests associated with the given function.\r\n\r\n    /include=<include list>\r\n      Runs only the tests that are in the given Categories;  the list \r\n      should be comma-delimited with no spaces.  It is not case-sensitive.\r\n\r\n    /exclude=<exclude list>\r\n      Runs only the tests that are not in the given Categories;  the list \r\n      should be comma-delimited with no spaces.  It is not case-sensitive.\r\n      This parameter is ignored if the /include parameter is included.\r\n\r\n    /owner=<owner name>\r\n      Runs only tests in classes marked with a TestOwner that matches the \r\n      given name.\r\n    \r\n    /xml=<filename>\r\n      Makes an xml file with info about the tests.  It is set to use the\r\n      TestingReport.xsl transform to make HTML.\r\n\r\n    /VerboseXML\r\n      Puts a record for each successful test into the XML, instead of just\r\n      failures.\r\n\r\n    /AllowAsserts\r\n      Does not handle Debug.Assert calls.  Unless you specify this, \r\n      Debug.Assert calls get turned into exceptions.\r\n\r\n    /SoftShutdown\r\n      Does not do a hard shutdown.  When this option is not set, the process is summarily \r\n      terminated at the end of testing to avoid nasty COM/Delphi/DLL unload \r\n      order explosions.  \r\n\r\n    /NoExceptions\r\n      Skips all tests marked with [TestException];  this is to ease debugging \r\n      other tests.\r\n");
          return 1;
        }
        bool flag1 = ConsoleTesterClass.FindArg("/silent", args);
        ConsoleTesterClass.g_bQuiet = flag1 || ConsoleTesterClass.FindArg("/quiet", args);
        ConsoleTesterClass.g_bVerbose = !ConsoleTesterClass.FindArg("/min", args);
        ConsoleTesterClass.g_bShowStackTrace = !ConsoleTesterClass.FindArg("/nostack", args);
        ConsoleTesterClass.g_bPrintSuccesses = ConsoleTesterClass.FindArg("/showall", args);
        ConsoleTesterClass.g_bFilterTrace = !ConsoleTesterClass.FindArg("/nofilter", args);
        bool flag2 = ConsoleTesterClass.FindArg("/pause", args);
        ConsoleTesterClass.g_bSupressSkipMessages = !ConsoleTesterClass.FindArg("/showskips", args);
        ConsoleTesterClass.g_bIncludeSuccessInXml = ConsoleTesterClass.FindArg("/verbosexml", args);
        ConsoleTesterClass.g_sClassToTest = ConsoleTesterClass.FindPrefixArg("/class", args);
        ConsoleTesterClass.g_sFunctionToTest = ConsoleTesterClass.FindPrefixArg("/function", args);
        ConsoleTesterClass.g_sIncludes = ConsoleTesterClass.FindPrefixArg("/include", args);
        ConsoleTesterClass.g_sExcludes = ConsoleTesterClass.FindPrefixArg("/exclude", args);
        ConsoleTesterClass.g_bUpdating = ConsoleTesterClass.FindArg("/update", args);
        ConsoleTesterClass.g_sOwnerOnly = ConsoleTesterClass.FindPrefixArg("/owner", args);
        ConsoleTesterClass.g_XmlOutputFile = ConsoleTesterClass.FindPrefixArg("/xml", args);
        ConsoleTesterClass.g_bSkipExceptions = ConsoleTesterClass.FindArg("/noexceptions", args);
        if (!ConsoleTesterClass.FindArg("/allowasserts", args))
          ConsoleTesterClass.HookAsserts();
        try
        {
          if (!flag1)
          {
            if (ConsoleTesterClass.g_sIncludes != "")
              Console.WriteLine("WARNING - Running tests only from these Categories: " + ConsoleTesterClass.g_sIncludes + "\r\n");
            else if (ConsoleTesterClass.g_sExcludes != "")
              Console.WriteLine("WARNING - Not running tests in these Categories: " + ConsoleTesterClass.g_sExcludes + "\r\n");
          }
          ConsoleTesterClass.DoTests(args);
          if (!flag1)
          {
            int num = ConsoleTesterClass.Successes + ConsoleTesterClass.Failures;
            Console.Write("\r\n{0} test{1} run.  {2} failure{3}.\r\n", new object[4]
            {
              (object) num,
              num == 1 ? (object) "" : (object) "s",
              (object) ConsoleTesterClass.Failures,
              ConsoleTesterClass.Failures == 1 ? (object) "" : (object) "s"
            });
            if (ConsoleTesterClass.Failures > 0)
              Console.WriteLine("TESTING FAILED!!!!\r\n");
          }
          if (flag2)
            Console.ReadLine();
          return ConsoleTesterClass.Failures > 0 ? 1 : 0;
        }
        finally
        {
          if (ConsoleTesterClass.g_XmlOutputFile != "")
            ConsoleTesterClass.WriteXmlFile();
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine("Unexpected exception: " + ex.Message);
        return 1;
      }
    }

    [DllImport("kernel32.dll")]
    private static extern bool TerminateProcess(IntPtr handle, int exitCode);

    private class TestRec : IComparable
    {
      public int Successes = 0;
      public int Fails = 0;
      public ArrayList Failures = new ArrayList();
      public ArrayList SuccessDescriptions = new ArrayList();
      public string Name;

      public int CompareTo(object obj)
      {
        ConsoleTesterClass.TestRec testRec = (ConsoleTesterClass.TestRec) obj;
        int num = testRec.Fails - this.Fails;
        if (num == 0)
          num = testRec.Successes - this.Successes;
        return num;
      }

      public TestRec(string sName) => this.Name = sName;

      public string GetFailureText()
      {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (ConsoleTesterClass.TestRec.TestFailure failure in this.Failures)
          stringBuilder.AppendFormat("<div>{0} - {1}</div>", (object) failure.Desc.TestedType.Assembly.GetName().Name, (object) failure.Desc.Description);
        return stringBuilder.ToString();
      }

      public class TestFailure
      {
        public TestDescription Desc;
        public Exception Error;

        public TestFailure(TestDescription desc, Exception x)
        {
          this.Desc = desc;
          this.Error = x;
        }
      }

      public class AlphaSorter : IComparer
      {
        public int Compare(object x, object y) => string.Compare(((ConsoleTesterClass.TestRec) x).Name, ((ConsoleTesterClass.TestRec) y).Name, true);
      }
    }
  }
}
