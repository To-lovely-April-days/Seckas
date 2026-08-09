using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Drivers;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Security;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using Application = System.Windows.Application;
using System.Text.RegularExpressions;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class FileManager : BindableBase, IPartImportsSatisfiedNotification
    {
        public void OnImportsSatisfied()
        {
            
        }

        private string PadNumbers(string input)
        {
            return Regex.Replace(input, "[0-9]+", (Match match) => match.Value.PadLeft(10, '0'));
        }
        private bool PassesFilter(string programName)
        {
            return Filter(new string[1] { programName }).Any();
        }

        private IEnumerable<string> Filter(IEnumerable<string> programs)
        {
            IProgramsFilter programsFilter = BootStrapper.GetInstances<IProgramsFilter>().FirstOrDefault();
            if (programsFilter == null)
            {
                return programs;
            }
            return programsFilter.FilterPrograms(programs);
        }

        public string BioFoundryFolder
        {
            get
            {
                string orDefault = BootStrapper.GetInstance<ConfigurationManager>().GetOrDefault("BioFoundryProgramsFolder", Program.DefaultBioFoundryFolder);
                if (!Directory.Exists(orDefault))
                {
                    return Program.DefaultBioFoundryFolder;
                }
                return orDefault;
            }
        }

        public ObservableCollection<ProgramInformation> GetProgramsFromFolder()
        {
            ObservableCollection<ProgramInformation> Programs = new ObservableCollection<ProgramInformation>();
            string[] directories = Directory.GetDirectories(BioFoundryFolder);
            foreach (string dirPath in directories)
            {
                if (!Programs.Any((ProgramInformation p) => p.ProgramFolderPath == dirPath) && Directory.GetFiles(dirPath).Any((string f) => f.ToLower().EndsWith(".pro")))
                {
                    ProgramInformation programInformation = new ProgramInformation(dirPath);
                    if (PassesFilter(programInformation.ProgramPath))
                    {
                        programInformation.IsFolderProgram = true;
                        Programs.Add(programInformation);
                    }
                }
            }
            IOrderedEnumerable<ProgramInformation> collection = Programs.OrderBy((ProgramInformation x) => PadNumbers(x.DisplayName));
            return new ObservableCollection<ProgramInformation>(collection);
        }





    }
}
