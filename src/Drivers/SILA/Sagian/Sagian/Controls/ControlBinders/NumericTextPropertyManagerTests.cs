
// Type: Sagian.Controls.ControlBinders.NumericTextPropertyManagerTests




using Sagian.TestingFramework;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace Sagian.Controls.ControlBinders
{
  [TestOwner("KMR")]
  internal class NumericTextPropertyManagerTests : TestSet
  {
    private NumericTextPropertyManagerTests.DerivedManager dm;

    private string DataProperty
    {
      get => "";
      set
      {
      }
    }

    protected internal override void SetupOnce() => this.dm = new NumericTextPropertyManagerTests.DerivedManager((object) this, "DataProperty", (object) new TextBox(), "Text", "TextChanged", "Text", new ControlBinder());

    private void Test(string control, string expectedData, string expectedControl)
    {
      string fromDataObject = this.dm.FromControl(control);
      if (fromDataObject != expectedData)
        TestSet.Fail(string.Format("Set text box to \"{0}\" and the data object has \"{1}\" instead of \"{2}\"", (object) control, (object) fromDataObject, (object) expectedData));
      string str = this.dm.FromDataObject(fromDataObject);
      if (!(str != expectedControl))
        return;
      TestSet.Fail(string.Format("Control of {0} set data object to \"{1}\" which set control to \"{2}\" instead of \"{3}\"", (object) control, (object) fromDataObject, (object) str, (object) expectedControl));
    }

    public void Test1()
    {
      string str1 = ":";
      string str2 = "2.5";
      this.Test(str2, str2, str2);
      string str3 = "2.a";
      this.Test(str3, str1 + str3, str3);
      string str4 = "44.";
      this.Test(str4, "44", str4);
      string str5 = str1;
      this.Test(str5, str1 + str5, str5);
      NumberFormatInfo numberFormat = CultureInfo.InvariantCulture.NumberFormat;
      string naNsymbol1 = numberFormat.NaNSymbol;
      this.Test(naNsymbol1, naNsymbol1, naNsymbol1);
      string positiveInfinitySymbol1 = numberFormat.PositiveInfinitySymbol;
      this.Test(positiveInfinitySymbol1, positiveInfinitySymbol1, positiveInfinitySymbol1);
      string negativeInfinitySymbol1 = numberFormat.NegativeInfinitySymbol;
      this.Test(negativeInfinitySymbol1, negativeInfinitySymbol1, negativeInfinitySymbol1);
      CultureInfo currentCulture = CultureInfo.CurrentCulture;
      NumberFormatInfo numberFormatInfo = (NumberFormatInfo) currentCulture.NumberFormat.Clone();
      numberFormatInfo.NumberDecimalSeparator = "*";
      numberFormatInfo.NegativeInfinitySymbol = "myNegInf";
      numberFormatInfo.PositiveInfinitySymbol = "myInf";
      numberFormatInfo.NaNSymbol = "non";
      Thread.CurrentThread.CurrentCulture = new CultureInfo(CultureInfo.CurrentCulture.Name)
      {
        NumberFormat = numberFormatInfo
      };
      string str6 = "4*5";
      this.Test(str6, "4.5", str6);
      string str7 = "4.5";
      this.Test(str7, str1 + str7, str7);
      string str8 = "4*";
      this.Test(str8, "4", str8);
      string naNsymbol2 = numberFormatInfo.NaNSymbol;
      this.Test(naNsymbol2, numberFormat.NaNSymbol, naNsymbol2);
      string positiveInfinitySymbol2 = numberFormatInfo.PositiveInfinitySymbol;
      this.Test(positiveInfinitySymbol2, numberFormat.PositiveInfinitySymbol, positiveInfinitySymbol2);
      string negativeInfinitySymbol2 = numberFormatInfo.NegativeInfinitySymbol;
      this.Test(negativeInfinitySymbol2, numberFormat.NegativeInfinitySymbol, negativeInfinitySymbol2);
      Thread.CurrentThread.CurrentCulture = currentCulture;
    }

    public class DerivedManager : NumericTextPropertyManager
    {
      public DerivedManager(
        object dataObject,
        string dataObjectPropertyName,
        object control,
        string controlPropertyName,
        string controlChangeEvent,
        string managedItemName,
        ControlBinder ControlBinder)
        : base(dataObject, dataObjectPropertyName, control, controlPropertyName, controlChangeEvent, managedItemName, true, ControlBinder)
      {
      }

      public string FromControl(string fromControl) => (string) this.MassageValueFromControl((object) fromControl);

      public string FromDataObject(string fromDataObject) => (string) this.MassageValueFromDataObject((object) fromDataObject);
    }
  }
}
