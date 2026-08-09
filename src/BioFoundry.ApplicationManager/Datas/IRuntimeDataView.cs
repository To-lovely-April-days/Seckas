using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public interface IRuntimeDataView
    {
        object View { get; }

        string Name { get; }

        void UpdateSelectedTable(DataTableDescription dataTableDescription);

        void Refresh();

        void ClearAssaySchedule();
    }
}
