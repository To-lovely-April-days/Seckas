 
using Sagian.TestingFramework;
using System.Diagnostics;
using System.Drawing;

namespace Utilities
{
  [Owner("Chris Payne")]
  public class DotGraph
  {
    public static Image Render(string dot)
    {
      Process process = Process.Start(new ProcessStartInfo(nameof (dot), "-Tpng")
      {
        UseShellExecute = false,
        CreateNoWindow = true,
        RedirectStandardInput = true,
        RedirectStandardOutput = true
      });
      process.StandardInput.Write(dot);
      process.StandardInput.Close();
      Image image = Image.FromStream(process.StandardOutput.BaseStream);
      process.WaitForExit();
      return image;
    }
  }
}
