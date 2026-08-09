using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.ViewModels;
using ScheduleLib.GanttChart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public delegate void OnStartWorkcellProcessDelegate(JobData jobData, List<string> errors); 
    public delegate void GetJobDataGanttRowsDelegate(JobData jobData, IEnumerable<Instrument> availableRobots, List<List<GanttRow>> listOfGanttRows, out string error); 
    public delegate string CalendarToolTipDelegate(IAssayData assayData, IEnumerable<IAssayData> allAssayData); 
    public delegate string CalendarAnnotationDelegate(IAssayData assayData, IEnumerable<IAssayData> allAssayData);
    public delegate string PlateLabelGanttTooltipDelegate(IAssayData assayData, string barcode, string workcellProcess, string runId);

    public class WorkcellProcessScheduleAction
    {
        public OnStartWorkcellProcessDelegate OnStartWorkcellProcess { get; set; }

        public GetJobDataGanttRowsDelegate GetJobDataGanttRows { get; set; }

        public CalendarToolTipDelegate CalendarToolTip { get; set; } = SchedulePluginBaseVM.DefaultCalendarToolTip;


        public CalendarAnnotationDelegate CalendarAnnotation { get; set; } = SchedulePluginBaseVM.DefaultCalendarAnnotation;


        public PlateLabelGanttTooltipDelegate PlateLabelGanttTooltip { get; set; } = SchedulePluginBaseVM.DefaultPlateLabelGanttTooltip;

    }
}
