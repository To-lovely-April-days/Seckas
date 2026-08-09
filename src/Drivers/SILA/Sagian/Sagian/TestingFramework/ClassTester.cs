
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text.RegularExpressions; 

namespace Sagian.TestingFramework
{
  [Tested(true)]
  public class ClassTester : MarshalByRefObject
  {
    private bool _SkipExceptionTests;
    private IList m_ResultList;

    public bool SkipExceptionTests
    {
      get => this._SkipExceptionTests;
      set => this._SkipExceptionTests = value;
    }

    private static StringCollection CommaListToCollection(string list)
    {
      StringCollection collection = new StringCollection();
      string str1 = list;
      char[] chArray = new char[1]{ ',' };
      foreach (string str2 in str1.Split(chArray))
      {
        if (str2.Trim() != "")
          collection.Add(str2.Trim().ToLower());
      }
      return collection;
    }

    public override object InitializeLifetimeService() => (object) null;

    private ArrayList OrderTypeItems(Type[] types)
    {
      ArrayList arrayList = new ArrayList(types.Length);
      int num = 0;
      foreach (Type type in types)
        arrayList.Add((object) new ClassTester.TypeItem(type, num++));
      arrayList.Sort();
      return arrayList;
    }

    public bool RunTestsOnAssembly(
      Assembly a,
      string sClass,
      string sFunction,
      string sIncludeCategories,
      string sExcludeCategories,
      bool bUpdating)
    {
      return this.RunTestsOnAssembly(a, sClass, sFunction, sIncludeCategories, sExcludeCategories, bUpdating, "");
    }

    public bool RunTestsOnAssembly(
      Assembly a,
      string sClass,
      string sFunction,
      string sIncludeCategories,
      string sExcludeCategories,
      bool bUpdating,
      string sOwner)
    {
      TestSet._Updating = bUpdating;
      bool flag1 = true;
      foreach (ClassTester.TypeItem orderTypeItem in this.OrderTypeItems(a.GetTypes()))
      {
        Type type = orderTypeItem.Type;
        if ((type.IsClass || type.IsValueType) && (sClass == "" || type.FullName.Replace("+", ".").IndexOf(sClass) >= 0))
        {
          bool flag2 = this.RunTestsOnClass(type, sFunction, sIncludeCategories == "" ? ClassTester.CommaListToCollection(sExcludeCategories) : ClassTester.CommaListToCollection(sIncludeCategories), sIncludeCategories == "", sOwner);
          flag1 = flag1 && flag2;
        }
      }
      return flag1;
    }

    public bool RunTestsOnAssembly(
      Assembly a,
      string sClass,
      string sFunction,
      string sIncludeCategories,
      string sExcludeCategories)
    {
      return this.RunTestsOnAssembly(a, sClass, sFunction, sIncludeCategories, sExcludeCategories, false);
    }

    public bool RunTestsOnAssembly(Assembly a, string sClass, string sFunction, bool bUpdating) => this.RunTestsOnAssembly(a, sClass, sFunction, "", "", bUpdating);

    public bool RunTestsOnAssembly(Assembly a, string sClass, string sFunction) => this.RunTestsOnAssembly(a, sClass, sFunction, false);

    [DllImport("kernel32.dll")]
    private static extern int GetConsoleWindow();

    private static bool RunningInConsole() => ClassTester.GetConsoleWindow() != 0;

    public event TestFailureDelegate Failure;

    public event TestSuccessDelegate Success;

    public IList ResultList => this.m_ResultList;

    public static void DefaultWriteMessage(string sMessage)
    {
      if (ClassTester.RunningInConsole())
      {
        Console.WriteLine(sMessage);
      }
      else
      {
        int num = (int) MessageBox.Show(sMessage);
      }
    }

    public void DefaultTestFailure(TestDescription Desc, Exception x) => ClassTester.DefaultWriteMessage(string.Format("FAILURE: {0}{1}", (object) Desc.Description.Trim(), x.Message == "" ? (object) "" : (object) (" - Exception text: " + x.Message.Trim())));

    public static string FilterLines(string sOriginal, string sRemove) => sOriginal == null ? (string) null : Regex.Replace(sOriginal, "^\\s*" + sRemove + ".*$", "", RegexOptions.Multiline);

    public static string FilterStackTrace(string s) => ClassTester.FilterLines(s, "at Sagian.TestingFramework").Trim('\n', '\r');

    public static string GetFilteredStackTrace(Exception x) => ClassTester.FilterStackTrace(x.StackTrace);

    public void ListTestFailure(TestDescription Desc, Exception x) => this.m_ResultList.Add((object) new TestResultRecord(false, Desc.Description, x.StackTrace == null ? "" : x.StackTrace, x.Message));

    protected void ListTestSuccess(TestDescription Desc) => this.m_ResultList.Add((object) new TestResultRecord(true, Desc.Description, "", ""));

    private void CallFailure(TestDescription Desc, Exception x)
    {
      if (this.Failure == null)
        return;
      this.Failure(Desc, x);
    }

    private void CallSuccess(TestDescription Desc)
    {
      if (this.Success == null)
        return;
      this.Success(Desc);
    }

    public ClassTester()
      : this((TestSuccessDelegate) null, (TestFailureDelegate) null)
    {
    }

    public ClassTester(TestSuccessDelegate Success, TestFailureDelegate ExceptionFailure)
    {
      this.Success = Success;
      if (ExceptionFailure == null)
        this.Failure = new TestFailureDelegate(this.DefaultTestFailure);
      else
        this.Failure = ExceptionFailure;
    }

    public ClassTester(bool bBuildList)
      : this((TestSuccessDelegate) null, (TestFailureDelegate) null)
    {
      if (!bBuildList)
        return;
      this.m_ResultList = (IList) new ArrayList(100);
      this.Success = new TestSuccessDelegate(this.ListTestSuccess);
      this.Failure = new TestFailureDelegate(this.ListTestFailure);
    }

    private bool RunTestsOnMethod(
      MethodInfo Method,
      ref object ObjectToTest,
      StringCollection Categories,
      bool bExcludeCategories,
      bool bBuildObjectForEachTest,
      out bool bHasTestAttributes)
    {
      bool flag1 = TestCategoriesAttribute.InCategoryList(Method, Categories);
      Type reflectedType = Method.ReflectedType;
      bool flag2 = true;
      TestAttribute[] customAttributes = (TestAttribute[]) Method.GetCustomAttributes(typeof (TestAttribute), false);
      bHasTestAttributes = customAttributes.Length > 0;
      Array.Sort((Array) customAttributes);
      foreach (TestAttribute testAttribute in customAttributes)
      {
        bool flag3 = flag1 || TestCategoriesAttribute.InCategoryList(testAttribute, Categories);
        if ((!flag3 || !bExcludeCategories) && (flag3 || bExcludeCategories) && (!this.SkipExceptionTests || !(testAttribute is TestExceptionAttribute)))
        {
          TestDescription Desc = new TestDescription(testAttribute.TestDescription(reflectedType, Method), testAttribute, reflectedType, Method);
          try
          {
            if (Method.IsStatic)
              ObjectToTest = (object) null;
            else if (ObjectToTest == null || testAttribute.ConstructorArgs != null)
            {
              ObjectToTest = testAttribute.ConstructorArgs == null ? this.BuildAndSetupTestClass(reflectedType, false) : testAttribute.ConstructObject(reflectedType, Method);
              if (ObjectToTest == null)
                return false;
            }
            if (ObjectToTest is TestSet)
              ((TestSet) ObjectToTest).Setup();
            try
            {
              testAttribute.RunTest(ObjectToTest, Method);
            }
            finally
            {
              if (ObjectToTest is TestSet)
                ((TestSet) ObjectToTest).Teardown();
            }
            this.CallSuccess(Desc);
          }
          catch (TargetInvocationException ex)
          {
            flag2 = false;
            this.CallFailure(Desc, ex.InnerException);
          }
          catch (Exception ex)
          {
            flag2 = false;
            this.CallFailure(Desc, ex);
          }
          if (bBuildObjectForEachTest)
            ObjectToTest = (object) null;
        }
      }
      return flag2;
    }

    private TestDescription TestSetMethodDescription(
      Type TheClass,
      MethodInfo Method)
    {
      return new TestDescription(string.Format("{0}.{1}", (object) TheClass.FullName, (object) Method.Name), (TestAttribute) null, TheClass, Method);
    }

    private bool RunTestMethod(
      ref object ObjectToTest,
      MethodInfo Method,
      StringCollection Categories,
      bool bExcludeCategories)
    {
      bool flag = TestCategoriesAttribute.InCategoryList(Method, Categories);
      if (flag && bExcludeCategories || !flag && !bExcludeCategories)
        return true;
      Type reflectedType = Method.ReflectedType;
      if (Method.GetParameters().Length != 0)
      {
        this.CallFailure(this.TestSetMethodDescription(reflectedType, Method), new Exception("Test method with arguments found in a TestSet class"));
      }
      else
      {
        TestDescription Desc = this.TestSetMethodDescription(reflectedType, Method);
        try
        {
          if (Method.IsStatic)
            ObjectToTest = (object) null;
          else if (ObjectToTest == null)
          {
            ObjectToTest = this.BuildAndSetupTestClass(reflectedType, true);
            if (ObjectToTest == null)
              return false;
          }
          if (ObjectToTest is TestSet)
            ((TestSet) ObjectToTest).Setup();
          try
          {
            Method.Invoke(ObjectToTest, new object[0]);
          }
          finally
          {
            if (ObjectToTest is TestSet)
              ((TestSet) ObjectToTest).Teardown();
          }
          this.CallSuccess(Desc);
          return true;
        }
        catch (TargetInvocationException ex)
        {
          this.CallFailure(Desc, ex.InnerException);
        }
        catch (Exception ex)
        {
          this.CallFailure(Desc, ex);
        }
      }
      return false;
    }

    public object BuildAndSetupTestClass(Type TheClass, bool catchIt)
    {
      object obj = (object) null;
      try
      {
        obj = ConstructorWrapper.BuildDefaultWrapper(TheClass).Call();
        if (obj is TestSet)
          ((TestSet) obj).SetupOnce();
      }
      catch (Exception ex)
      {
        if (catchIt)
          this.CallFailure(new TestDescription(string.Format("Failure during SetupOnce or constructor of {0}", (object) TheClass.FullName), (TestAttribute) null, TheClass, (MethodInfo) null), ex);
        else
          throw;
      }
      return obj;
    }

    public void TeardownTestClass(TestSet Instance)
    {
      if (Instance == null)
        return;
      try
      {
        Instance.TeardownOnce();
      }
      catch (Exception ex)
      {
        this.CallFailure(new TestDescription(string.Format("Failure during TeardownOnce of {0}", (object) Instance.GetType().FullName), (TestAttribute) null, Instance.GetType(), (MethodInfo) null), ex);
      }
    }

    private bool BuildObjectForEveryTest(Type TheClass) => TheClass.GetCustomAttributes(typeof (TestSet.ConstructOnceAttribute), false).Length != 1;

    public bool RunTestsOnClass(
      Type TheClass,
      string sFunction,
      StringCollection Categories,
      bool bExcludeCategories)
    {
      return this.RunTestsOnClass(TheClass, sFunction, Categories, bExcludeCategories, "");
    }

    private ArrayList OrderMethodInfoItems(ArrayList methods)
    {
      ArrayList arrayList = new ArrayList(methods.Count);
      int num = 0;
      foreach (MethodInfo method in methods)
        arrayList.Add((object) new ClassTester.MethodInfoItem(method, num++));
      arrayList.Sort();
      return arrayList;
    }

    private ArrayList GetTestMethods(Type onType)
    {
      if (!typeof (TestSet).IsAssignableFrom(onType) || onType.IsDefined(typeof (DoNotRunInheritedTestsAttribute), false))
        return new ArrayList((ICollection) onType.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
      ArrayList testMethods = new ArrayList();
      foreach (MethodInfo method in onType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public))
      {
        if (method.DeclaringType != typeof (object) && method.DeclaringType != typeof (TestSet))
          testMethods.Add((object) method);
      }
      return testMethods;
    }

    public bool RunTestsOnClass(
      Type TheClass,
      string sFunction,
      StringCollection Categories,
      bool bExcludeCategories,
      string owner)
    {
      if (TheClass == typeof (TestSet) || typeof (TestSet).IsAssignableFrom(TheClass) && TheClass.IsAbstract || owner != "" && string.Compare(OwnerAttribute.GetOwner(TheClass), owner, true) != 0)
        return true;
      bool flag1 = TestCategoriesAttribute.InCategoryList(TheClass, Categories);
      if (flag1 && bExcludeCategories)
        return true;
      if (flag1 && !bExcludeCategories)
      {
        Categories = new StringCollection();
        bExcludeCategories = true;
      }
      bool flag2 = true;
      bool flag3 = typeof (TestSet).IsAssignableFrom(TheClass);
      bool bBuildObjectForEachTest = flag3 && this.BuildObjectForEveryTest(TheClass) || !flag3;
      object ObjectToTest = (object) null;
      foreach (ClassTester.MethodInfoItem orderMethodInfoItem in this.OrderMethodInfoItems(this.GetTestMethods(TheClass)))
      {
        MethodInfo methodInfo = orderMethodInfoItem.MethodInfo;
        bool bHasTestAttributes;
        if (sFunction == "" || sFunction == methodInfo.Name)
        {
          if (!flag3)
            flag2 &= this.RunTestsOnMethod(methodInfo, ref ObjectToTest, Categories, bExcludeCategories, bBuildObjectForEachTest, out bHasTestAttributes);
          else if (methodInfo.IsPublic)
          {
            try
            {
              this.RunTestsOnMethod(methodInfo, ref ObjectToTest, Categories, bExcludeCategories, bBuildObjectForEachTest, out bHasTestAttributes);
              if (!bHasTestAttributes)
                flag2 &= this.RunTestMethod(ref ObjectToTest, methodInfo, Categories, bExcludeCategories);
            }
            catch (Exception ex)
            {
              this.CallFailure(this.TestSetMethodDescription(TheClass, methodInfo), ex);
            }
            if (bBuildObjectForEachTest)
            {
              if (ObjectToTest is TestSet)
                this.TeardownTestClass((TestSet) ObjectToTest);
              ObjectToTest = (object) null;
            }
          }
        }
      }
      if (ObjectToTest != null && flag3)
        this.TeardownTestClass((TestSet) ObjectToTest);
      return flag2;
    }

    public bool RunTestsOnClass(Type TheClass, string sFunction) => this.RunTestsOnClass(TheClass, sFunction, new StringCollection(), true);

    public bool RunTestsOnCurrentAssembly(bool bUpdating) => this.RunTestsOnAssembly(Assembly.GetCallingAssembly(), "", "", bUpdating);

    public bool RunTestsOnCurrentAssembly() => this.RunTestsOnCurrentAssembly(false);

    public bool RunTestsOnAssembly(
      string sAssemblyFile,
      string sClass,
      string sFunction,
      string sIncludeCategories,
      string sExcludeCategories)
    {
      return this.RunTestsOnAssembly(Assembly.LoadFrom(sAssemblyFile), sClass, sFunction, sIncludeCategories, sExcludeCategories);
    }

    public bool RunTestsOnAssembly(string sAssemblyFile, string sClass, string sFunction) => this.RunTestsOnAssembly(sAssemblyFile, sClass, sFunction, "", "");

    public bool RunTestsOnAssembly(
      string sAssemblyFile,
      string sClass,
      string sFunction,
      string sIncludeCategories,
      string sExcludeCategories,
      bool bUpdating)
    {
      return this.RunTestsOnAssembly(Assembly.LoadFrom(sAssemblyFile), sClass, sFunction, sIncludeCategories, sExcludeCategories, bUpdating);
    }

    public bool RunTestsOnAssembly(
      string sAssemblyFile,
      string sClass,
      string sFunction,
      bool bUpdating)
    {
      return this.RunTestsOnAssembly(sAssemblyFile, sClass, sFunction, "", "", bUpdating);
    }

    public static void GetAssemblyFileAndPath(
      string sAssemblyFile,
      out string sFile,
      out string sPath)
    {
      sPath = Path.GetDirectoryName(sAssemblyFile);
      if (!Path.IsPathRooted(sPath))
        sPath = Path.Combine(Environment.CurrentDirectory, sPath);
      sFile = Path.GetFileName(sAssemblyFile);
    }

    public void CheckAssembly(string sAssemblyFile) => Assembly.LoadFrom(sAssemblyFile);

    public static void CheckAssemblyInIsolation(string sAssemblyFile)
    {
      string sFile;
      string sPath;
      ClassTester.GetAssemblyFileAndPath(sAssemblyFile, out sFile, out sPath);
      ClassTester Tester;
      ClassTester.LoadTesterInDomain(sPath, out AppDomain _, out Tester);
      Tester.CheckAssembly(Path.Combine(sPath, sFile));
    }

    public static void LoadTesterInDomain(
      string sPath,
      out AppDomain NewDomain,
      out ClassTester Tester)
    {
      NewDomain = AppDomain.CreateDomain("TestDomain", (Evidence) null, sPath, "", false);
      Tester = (ClassTester) NewDomain.CreateInstanceAndUnwrap("TestingFramework", "Sagian.TestingFramework.ClassTester", true, BindingFlags.Default, (Binder) null, new object[1]
      {
        (object) true
      }, (CultureInfo) null, (object[]) null, (Evidence) null);
    }

    public static bool RunTestsOnAssemblyInIsolation(
      string sAssemblyFile,
      string sClass,
      string sFunction,
      string sIncludeCategories,
      string sExcludeCategories,
      StringTestSuccessDelegate OnSuccess,
      StringTestFailureDelegate OnFail,
      bool bUpdating)
    {
      string sFile;
      string sPath;
      ClassTester.GetAssemblyFileAndPath(sAssemblyFile, out sFile, out sPath);
      AppDomain NewDomain;
      ClassTester Tester;
      ClassTester.LoadTesterInDomain(sPath, out NewDomain, out Tester);
      bool flag = Tester.RunTestsOnAssembly(Path.Combine(sPath, sFile), sClass, sFunction, sIncludeCategories, sExcludeCategories, bUpdating);
      foreach (TestResultRecord result in (IEnumerable) Tester.ResultList)
      {
        if (result.bSuccess)
        {
          if (OnSuccess != null)
            OnSuccess(result.sTestDesc);
        }
        else
        {
          flag = false;
          if (OnFail != null)
            OnFail(result.sTestDesc, result.sStackTrace, result.sExceptionText);
        }
      }
      AppDomain.Unload(NewDomain);
      return flag;
    }

    public static bool RunTestsOnAssemblyInIsolation(
      string sAssemblyFile,
      string sClass,
      string sFunction,
      StringTestSuccessDelegate OnSuccess,
      StringTestFailureDelegate OnFail)
    {
      return ClassTester.RunTestsOnAssemblyInIsolation(sAssemblyFile, sClass, sFunction, "", "", OnSuccess, OnFail, false);
    }

    private class TypeItem : IComparable
    {
      public Type Type;
      public int OriginalOrder;

      public TypeItem(Type type, int originalOrder)
      {
        this.Type = type;
        this.OriginalOrder = originalOrder;
      }

      public int CompareTo(object obj)
      {
        ClassTester.TypeItem typeItem = (ClassTester.TypeItem) obj;
        double order1;
        if (!TestOrderAttribute.GetOrder(this.Type, out order1))
          order1 = 0.0;
        double order2;
        if (!TestOrderAttribute.GetOrder(typeItem.Type, out order2))
          order2 = 0.0;
        if (order1 < order2)
          return -1;
        return order2 < order1 ? 1 : this.OriginalOrder - typeItem.OriginalOrder;
      }
    }

    private class MethodInfoItem : IComparable
    {
      public MethodInfo MethodInfo;
      public int OriginalOrder;

      public MethodInfoItem(MethodInfo methodInfo, int originalOrder)
      {
        this.MethodInfo = methodInfo;
        this.OriginalOrder = originalOrder;
      }

      public int CompareTo(object obj)
      {
        ClassTester.MethodInfoItem methodInfoItem = (ClassTester.MethodInfoItem) obj;
        double order1;
        bool order2 = TestOrderAttribute.GetOrder(this.MethodInfo, out order1);
        double order3;
        bool order4 = TestOrderAttribute.GetOrder(methodInfoItem.MethodInfo, out order3);
        if (order2 && !order4)
          return 1;
        if (order4 && !order2)
          return -1;
        if (order4 && order2)
        {
          if (order1 < order3)
            return -1;
          if (order3 < order1)
            return 1;
        }
        return this.OriginalOrder - methodInfoItem.OriginalOrder;
      }
    }
  }
}
