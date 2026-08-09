using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class FileUtilities
    {
        public static bool IsNetAssembly(string path)
        {
            StringBuilder stringBuilder = new StringBuilder(256);
            int written;
            return GetFileVersion(path, stringBuilder, stringBuilder.Capacity, out written) == 0;
        }

        [DllImport("mscoree.dll", CharSet = CharSet.Unicode)]
        private static extern int GetFileVersion(string path, StringBuilder buffer, int buflen, out int written);
    }
}
