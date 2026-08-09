
// Type: Sagian.Controls.ImageMenuItemDesigner




using Sagian.TestingFramework;
using System.Collections;
using System.ComponentModel.Design;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ImageMenuItemDesigner : ComponentDesigner
  {
    protected override void PreFilterProperties(IDictionary properties)
    {
      base.PreFilterProperties(properties);
      properties.Remove((object) "OwnerDraw");
      properties.Remove((object) "DrawItem");
      properties.Remove((object) "MeasureItem");
    }
  }
}
