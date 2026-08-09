using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class CoerceValidFileName
    {
        public static string MakeValid(string filename)
        {
            string arg = Regex.Escape(new string(Path.GetInvalidFileNameChars()));
            string pattern = $"[{arg}]+";
            string[] obj = new string[25]
            {
                "CON", "PRN", "AUX", "CLOCK$", "NUL", "COM0", "COM1", "COM2", "COM3", "COM4",
                "COM5", "COM6", "COM7", "COM8", "COM9", "LPT0", "LPT1", "LPT2", "LPT3", "LPT4",
                "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
            };
            string text = Regex.Replace(filename, pattern, "_");
            string[] array = obj;
            foreach (string arg2 in array)
            {
                string pattern2 = $"^{arg2}\\.";
                text = Regex.Replace(text, pattern2, "_reservedWord_.", RegexOptions.IgnoreCase);
            }
            return text;
        }
    }
}
