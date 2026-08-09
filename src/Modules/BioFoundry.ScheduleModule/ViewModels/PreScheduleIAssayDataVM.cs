using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.ViewModels.ScheduleViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ScheduleModule.ViewModels
{
    public class PreScheduleIAssayDataVM : ScheduleIAssayDataVM
    {
        protected override void OnBarcodesChanged()
        {
        }

        public PreScheduleIAssayDataVM(Dictionary<string, TimeBlock> runAfterAssayNames, TimeSequence<TimeBlock> allConflictingCalendarEvents, JobData jobData, DateTime earliestAllowed, Action<TimeSequence<TimeBlock>, List<string>, bool> updateCalendarAction, Action onAddToScheduleAction, Action onCancelSchedulingAction)
            : base(runAfterAssayNames, allConflictingCalendarEvents, jobData, earliestAllowed, updateCalendarAction, onAddToScheduleAction, onCancelSchedulingAction)
        {
            _addToScheduleActionCanExecute = () => !string.IsNullOrEmpty(UserLabel);
        }

        protected override TimeBlock GetTimeBlockByRunId(string assayId)
        {
            if (!string.IsNullOrEmpty(assayId) && _runAfterAssayNames != null && _runAfterAssayNames.ContainsKey(assayId))
            {
                return _runAfterAssayNames[assayId];
            }
            return null;
        }
    }
}
