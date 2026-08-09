 
using Sagian.TestingFramework;
using System;

namespace Sagian.Reflection
{
  internal class EnumDecoratorTests : TestSet
  {
    public void MapForwardBackward()
    {
      TestSet.Assert((string) EnumDecorator.GetDecoration((Enum) EnumDecoratorTests.Test1.val1, "Goo") == "Bar");
      TestSet.Assert((string) EnumDecorator.GetDecoration((Enum) EnumDecoratorTests.Test1.val2, "Goo") == "zip");
      TestSet.Assert((string) EnumDecorator.GetDecoration((Enum) EnumDecoratorTests.Test1.chicken, "gOO") == "zipper");
      TestSet.Assert((string) EnumDecorator.GetDecoration((Enum) EnumDecoratorTests.Test1.chicken, "gOOp") == null);
      TestSet.Assert((EnumDecoratorTests.Test1) EnumDecorator.DecorationToValue(typeof (EnumDecoratorTests.Test1), "goo", (object) "ziP") == EnumDecoratorTests.Test1.val2);
      TestSet.Assert((EnumDecoratorTests.Test1) EnumDecorator.DecorationToValue(typeof (EnumDecoratorTests.Test1), "goo", (object) "ziPpeR") == EnumDecoratorTests.Test1.chicken);
      TestSet.Assert((EnumDecoratorTests.Test1) EnumDecorator.DecorationToValue(typeof (EnumDecoratorTests.Test1), "goo", (object) "Bar") == EnumDecoratorTests.Test1.val1);
      TestSet.Assert(EnumDecorator.DecorationToValue(typeof (EnumDecoratorTests.Test1), "goo", (object) "Barf") == null);
      TestSet.Assert(EnumDecorator.DecorationToValue(typeof (EnumDecoratorTests.Test1), "goo", (object) null) == null);
      TestSet.Assert(EnumDecorator.DecorationToValue(typeof (EnumDecoratorTests.Test1), "goo", (object) "") == null);
      TestSet.Assert((EnumDecoratorTests.Test1) EnumDecorator.DecorationToValue(typeof (EnumDecoratorTests.Test1), "num", (object) 1) == EnumDecoratorTests.Test1.thang1);
      TestSet.Assert((EnumDecoratorTests.Test1) EnumDecorator.DecorationToValue(typeof (EnumDecoratorTests.Test1), "num", (object) 2) == EnumDecoratorTests.Test1.thang2);
    }

    public void EnumLabelTests()
    {
      TestSet.Assert(EnumLabel.Get((Enum) EnumDecoratorTests.LabelMe.Goo) == "Goo is good stuff");
      TestSet.Assert(EnumLabel.Get((Enum) EnumDecoratorTests.LabelMe.Rice) == "Rice is boring");
      TestSet.Assert(EnumLabel.Get((Enum) EnumDecoratorTests.LabelMe.Chicken) == "Tasty chicken");
      TestSet.Assert(EnumLabel.Get((Enum) EnumDecoratorTests.LabelMe.Not) == "Not");
      TestSet.Assert((EnumDecoratorTests.LabelMe) EnumLabel.LabelToEnum(typeof (EnumDecoratorTests.LabelMe), "Goo is good stuff") == EnumDecoratorTests.LabelMe.Goo);
      TestSet.Assert((EnumDecoratorTests.LabelMe) EnumLabel.LabelToEnum(typeof (EnumDecoratorTests.LabelMe), "Rice is boring") == EnumDecoratorTests.LabelMe.Rice);
      TestSet.Assert((EnumDecoratorTests.LabelMe) EnumLabel.LabelToEnum(typeof (EnumDecoratorTests.LabelMe), "Tasty chicken") == EnumDecoratorTests.LabelMe.Chicken);
      TestSet.Assert(EnumLabel.LabelToEnum(typeof (EnumDecoratorTests.LabelMe), "Bad chicken") == null);
    }

    private enum Test1
    {
      [EnumDecoration("Goo", "Bar")] val1,
      [EnumDecoration("we", "Bar"), EnumDecoration("Goo", "zip")] val2,
      [EnumDecoration("we", "goo"), EnumDecoration("gOo", "zipper"), EnumDecoration("alpha", "mum")] chicken,
      [EnumDecoration("num", 1)] thang1,
      [EnumDecoration("num", 2)] thang2,
    }

    private enum LabelMe
    {
      [EnumLabel("Goo is good stuff")] Goo,
      [EnumLabel("Rice is boring")] Rice,
      [EnumLabel("Tasty chicken")] Chicken,
      Not,
    }
  }
}
