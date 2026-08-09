using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Managers;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Storages
{
    public class Content : BindableBase
    {
        private string ZonePrivate;

        private bool IsSelectedPrivate;

        private string LabwarePrivate = string.Empty;

        public string Name { get; set; }

        public bool IsSelected
        {
            get
            {
                return IsSelectedPrivate;
            }
            set
            {
                SetProperty(ref IsSelectedPrivate, value);
            }
        }

        public string Zone
        {
            get
            {
                return ZonePrivate;
            }
            set
            {
                SetProperty(ref ZonePrivate, value);
            }
        }

        public string Labware
        {
            get
            {
                return LabwarePrivate;
            }
            set
            {
                SetProperty(ref LabwarePrivate, value);
            }
        }

        public static List<string> AllLabware => new string[1] { "" }.Concat(BootStrapper.GetInstance<LabwareManager>().Labware.Select((LabwareDefinition l) => l.Name)).ToList();

        public virtual void Clear()
        {
        }
    }
}
