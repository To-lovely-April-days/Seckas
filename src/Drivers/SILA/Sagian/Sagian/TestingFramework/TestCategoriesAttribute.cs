
using System;
using System.Collections.Specialized;
using System.Reflection;

namespace Sagian.TestingFramework
{
  [Tested(true)]
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
  [Serializable]
  public class TestCategoriesAttribute : Attribute
  {
    public string Categories;

    public TestCategoriesAttribute(string sCategories) => this.Categories = sCategories;

    public static string GetCategories(Type t)
    {
      TestCategoriesAttribute[] customAttributes = (TestCategoriesAttribute[]) t.GetCustomAttributes(typeof (TestCategoriesAttribute), false);
      return customAttributes.Length != 0 ? customAttributes[0].Categories : "";
    }

    private static bool StrFind(string[] Find, StringCollection InList)
    {
      for (int index = 0; index < Find.Length; ++index)
      {
        if (Find[index].Trim() != "" && InList.Contains(Find[index].ToLower().Trim()))
          return true;
      }
      return false;
    }

    public static bool InCategoryList(Type t, StringCollection CategoryList) => TestCategoriesAttribute.StrFind(TestCategoriesAttribute.GetCategories(t).Split(','), CategoryList);

    public static string GetCategories(MethodInfo m)
    {
      TestCategoriesAttribute[] customAttributes = (TestCategoriesAttribute[]) m.GetCustomAttributes(typeof (TestCategoriesAttribute), false);
      return customAttributes.Length != 0 ? customAttributes[0].Categories : "";
    }

    public static bool InCategoryList(MethodInfo m, StringCollection CategoryList) => TestCategoriesAttribute.StrFind(TestCategoriesAttribute.GetCategories(m).Split(','), CategoryList);

    public static bool InCategoryList(TestAttribute t, StringCollection CategoryList) => TestCategoriesAttribute.StrFind(t.Categories.Split(','), CategoryList);
  }
}
