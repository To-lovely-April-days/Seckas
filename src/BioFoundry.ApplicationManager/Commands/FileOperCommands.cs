using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.ApplicationManager.Commands
{
    public static class FileOperCommands
    {
        public static RoutedCommand Create { get; private set; }

        public static RoutedCommand Open { get; private set; }

        public static RoutedCommand Save { get; private set; }

        public static RoutedCommand SaveAs { get; private set; }
         

        static FileOperCommands()
        {
            Create = new RoutedCommand("Create", typeof(FileOperCommands));
            Open = new RoutedCommand("Open", typeof(FileOperCommands));
            Save = new RoutedCommand("Save", typeof(FileOperCommands));
            SaveAs = new RoutedCommand("SaveAs", typeof(FileOperCommands)); 
        }
    }
}
