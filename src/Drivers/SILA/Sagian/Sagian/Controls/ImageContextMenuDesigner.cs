
// Type: Sagian.Controls.ImageContextMenuDesigner




using Sagian.TestingFramework;
using System.Collections;
using System.ComponentModel.Design;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ImageContextMenuDesigner : ComponentDesigner
  {
    protected override void PreFilterProperties(IDictionary properties)
    {
      base.PreFilterProperties(properties);
      properties.Remove((object) "MenuItems");
    }
  }
}
