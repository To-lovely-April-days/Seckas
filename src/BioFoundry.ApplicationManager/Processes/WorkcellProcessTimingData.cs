using BioFoundry.ApplicationManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    internal class WorkcellProcessTimingData
    {
        public WorkcellProcessData.SummaryStats ExecutionTime { get; set; }

        public WorkcellProcessData.SummaryStats RobotGetTime { get; set; }

        public WorkcellProcessData.SummaryStats RobotPutTime { get; set; }

        public static double GetValidOrDefault(PlateProcessTimingImportPromptVM.ApplyTimingEnum applyTiming, WorkcellProcessData.SummaryStats stats, double defaultTime)
        {
            if (stats == null)
            {
                return defaultTime;
            }
            return applyTiming switch
            {
                PlateProcessTimingImportPromptVM.ApplyTimingEnum.Average => stats.Average,
                PlateProcessTimingImportPromptVM.ApplyTimingEnum.Median => stats.Median,
                PlateProcessTimingImportPromptVM.ApplyTimingEnum.Maximum => stats.Maximum,
                _ => stats.Minimum,
            };
        }
    }
}
