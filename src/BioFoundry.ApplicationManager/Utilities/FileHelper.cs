using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class FileHelper
    {
        public static bool PathContainsIllegalCharacters(string path)
        {
            return GetInvalidCharactersInPath(path).Any();
        }

        public static bool PathContainsIllegalCharacters(string path, out string invalidCharacters)
        {
            invalidCharacters = string.Empty;
            IEnumerable<char> invalidCharactersInPath = GetInvalidCharactersInPath(path);
            invalidCharacters = string.Join(",", from c in invalidCharactersInPath.Distinct()
                                                 select c.ToString());
            return invalidCharactersInPath.Any();
        }

        public static IEnumerable<char> GetInvalidCharactersInPath(string path)
        {
            foreach (char item in Path.GetInvalidPathChars().Concat(Path.GetInvalidFileNameChars()))
            {
                if (path.Contains(item))
                {
                    yield return item;
                }
            }
        }
    }
}
