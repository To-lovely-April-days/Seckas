using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Programes
{
    public interface IProgramWindow
    {
        FileInfo ProgramFileInfo { get; }

        Window Owner { get; set; }

        WindowStartupLocation WindowStartupLocation { get; set; }

        bool? ShowDialog();
    }
}
