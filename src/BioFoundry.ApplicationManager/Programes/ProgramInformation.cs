using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Programes
{
    public class ProgramInformation
    { 
            public string ProgramFolderPath { get; set; }

            public string ProgramPath
            {
                get
                {
                    if (!Directory.Exists(ProgramFolderPath))
                    {
                        return null;
                    }
                    return (from f in Directory.GetFiles(ProgramFolderPath)
                            where f.EndsWith(".pro")
                            select f).FirstOrDefault();
                }
            }

            public string DisplayName
            {
                get
                {
                    if (string.IsNullOrEmpty(ProgramPath))
                    {
                        return "";
                    }
                    string[] source = ProgramPath.Split('\\');
                    return source.Last().Remove(source.Last().Count() - 4);
                }
            }

         public bool IsCurrentProgram { get; set; }

        public bool IsFolderProgram { get; set; }

            public string LayoutImagePath
            {
                get
                {
                    if (!Directory.Exists(ProgramFolderPath + "\\Data"))
                    {
                        return null;
                    }
                    return (from f in Directory.GetFiles(ProgramFolderPath + "\\Data")
                            where f.EndsWith("LayoutImage.png")
                            select f).FirstOrDefault();
                }
            }

            public ProgramInformation(string path)
            {
                ProgramFolderPath = path;
            }
        }
    }
