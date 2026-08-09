
// Type: Sagian.Controls.AlphaImageUIEditor




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class AlphaImageUIEditor : UITypeEditor
  {
    public override object EditValue(
      ITypeDescriptorContext context,
      IServiceProvider provider,
      object value)
    {
      if (context == null || context.Instance == null || provider == null)
        return value;
      IWindowsFormsEditorService service1 = (IWindowsFormsEditorService) provider.GetService(typeof (IWindowsFormsEditorService));
      if (service1 != null)
      {
        IDesignerHost service2 = (IDesignerHost) provider.GetService(typeof (IDesignerHost));
        AlphaImageListEditor dialog = new AlphaImageListEditor((AlphaImageList) context.Instance, service2);
        if (service1.ShowDialog((Form) dialog) == DialogResult.OK)
          ((IComponentChangeService) provider.GetService(typeof (IComponentChangeService)))?.OnComponentChanged(context.Instance, (MemberDescriptor) null, (object) null, (object) null);
      }
      return value;
    }

    public override UITypeEditorEditStyle GetEditStyle(
      ITypeDescriptorContext context)
    {
      return context != null && context.Instance != null ? UITypeEditorEditStyle.Modal : base.GetEditStyle(context);
    }
  }
}
