
// Type: Sagian.Controls.Grid.IBoundedNumericValue




using System;

namespace Sagian.Controls.Grid
{
  public interface IBoundedNumericValue
  {
    Decimal MinimumValue { get; set; }

    Decimal MaximumValue { get; set; }
  }
}
