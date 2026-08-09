using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Datas
{
    public class DataTableDescription : BindableBase, ISelectable
    {
        private string NamePrivate;

        private bool ClearAtBeginningOfRunPrivate;

        public string Name
        {
            get
            {
                return NamePrivate;
            }
            set
            {
             SetProperty(ref NamePrivate, value);
            }
        }

        public bool ClearAtBeginningOfRun
        {
            get
            {
                return ClearAtBeginningOfRunPrivate;
            }
            set
            {
                if (ClearAtBeginningOfRunPrivate != value)
                {
                    SetProperty(ref ClearAtBeginningOfRunPrivate, value);
                    if (BootStrapCache.ProgramManager.CurrentProgram != null)
                    {
                        BootStrapCache.ProgramManager.CurrentProgram.HasBeenModified = true;
                    }
                }
            }
        }

        public List<ColumnInfo> ColumnInfos { get; set; }

        [XmlIgnore]
        public bool IsSelected { get; set; }

        public DataTableDescription()
        {
            ColumnInfos = new List<ColumnInfo>();
        }

        public void Clear()
        {
        }

        public string Lookup(string key, string column)
        {
            return null;
        }

        public override string ToString()
        {
            return Name.Replace('_', ' ');
        }
    }
}
