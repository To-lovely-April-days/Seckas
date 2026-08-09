

using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace Sagian.IS.Modules.CustomLengthShuttle.Shaders
{
  public class GrayscaleEffect : ShaderEffect
  {
    public static DependencyProperty InputProperty = ShaderEffect.RegisterPixelShaderSamplerProperty(nameof (Input), typeof (GrayscaleEffect), 0);
    public static DependencyProperty FactorProperty = DependencyProperty.Register(nameof (Factor), typeof (double), typeof (GrayscaleEffect), (PropertyMetadata) new UIPropertyMetadata((object) 0.0, ShaderEffect.PixelShaderConstantCallback(0)));

    public GrayscaleEffect()
    {
      Uri uri = new Uri("pack://application:,,,/ServoShuttle;component/Shaders/GrayscaleEffect.ps");
      this.PixelShader = new PixelShader()
      {
        UriSource = uri
      };
      this.UpdateShaderValue(GrayscaleEffect.InputProperty);
      this.UpdateShaderValue(GrayscaleEffect.FactorProperty);
    }

    public virtual Brush Input
    {
      get => (Brush) this.GetValue(GrayscaleEffect.InputProperty);
      set => this.SetValue(GrayscaleEffect.InputProperty, (object) value);
    }

    public virtual double Factor
    {
      get => (double) this.GetValue(GrayscaleEffect.FactorProperty);
      set => this.SetValue(GrayscaleEffect.FactorProperty, (object) value);
    }
  }
}
