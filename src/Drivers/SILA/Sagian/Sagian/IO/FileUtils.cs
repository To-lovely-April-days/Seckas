 
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;

namespace Sagian.IO
{
  [Owner("Jason Parkhurst")]
  public class FileUtils
  {
    protected FileUtils()
    {
    }

    //public static bool IsSameFile(string path1, string path2)
    //{
    //  string fileUid1 = FileUtils.GetFileUID(path1);
    //  if (fileUid1 == null)
    //    return false;
    //  string fileUid2 = FileUtils.GetFileUID(path2);
    //  return fileUid2 != null && fileUid1 == fileUid2;
    //}

    //public static string GetFileUID(string path)
    //{
    //  IntPtr file = NativeMethods.CreateFile(path, 0U, 3U, IntPtr.Zero, 3U, 33554432U, IntPtr.Zero);
    //  if (file.ToInt32() == -1)
    //    return (string) null;
    //  try
    //  {
    //    NativeMethods.BY_HANDLE_FILE_INFORMATION lpFileInformation;
    //    return !NativeMethods.GetFileInformationByHandle(file, out lpFileInformation) ? (string) null : string.Format("{0:X8}{1:X8}{2:X8}", (object) lpFileInformation.dwVolumeSerialNumber, (object) lpFileInformation.nFileIndexHigh, (object) lpFileInformation.nFileIndexLow);
    //  }
    //  finally
    //  {
    //    NativeMethods.CloseHandle(file);
    //  }
    //}

    private static ICollection GetFilesFromMask(string mask)
    {
      if (mask.IndexOfAny(new char[2]{ '*', '?' }) == -1 && Directory.Exists(mask))
      {
        ArrayList filesFromMask = new ArrayList((ICollection) Directory.GetFiles(mask, "*.dll"));
        filesFromMask.AddRange((ICollection) Directory.GetFiles(mask, "*.exe"));
        return (ICollection) filesFromMask;
      }
      string path = Path.GetDirectoryName(mask);
      if (path == "")
        path = ".";
      return (ICollection) Directory.GetFiles(path, Path.GetFileName(mask));
    }

    public static StringDictionary GetBinariesFromMasks(string[] args) => FileUtils.GetBinariesFromMasks(args, 0);

    public static StringDictionary GetBinariesFromMasks(
      string[] args,
      int startIndex)
    {
      StringDictionary binariesFromMasks = new StringDictionary();
      bool flag = false;
      for (int index = startIndex; index < args.Length; ++index)
      {
        if (args[index].Length > 0 && !args[index].StartsWith("/") && !args[index].StartsWith("-") && !args[index].StartsWith("!"))
        {
          flag = true;
          foreach (string key in (IEnumerable) FileUtils.GetFilesFromMask(args[index]))
            binariesFromMasks.Add(key, "X");
        }
      }
      if (!flag)
      {
        foreach (string key in (IEnumerable) FileUtils.GetFilesFromMask("*.dll"))
          binariesFromMasks.Add(key, "X");
        foreach (string key in (IEnumerable) FileUtils.GetFilesFromMask("*.exe"))
          binariesFromMasks.Add(key, "X");
      }
      for (int index = startIndex; index < args.Length; ++index)
      {
        if (args[index].Length > 0 && !args[index].StartsWith("/") && args[index].StartsWith("!"))
        {
          foreach (string key in (IEnumerable) FileUtils.GetFilesFromMask(args[index].Substring(1, args[index].Length - 1)))
            binariesFromMasks.Remove(key);
        }
      }
      return binariesFromMasks;
    }
  }
}
