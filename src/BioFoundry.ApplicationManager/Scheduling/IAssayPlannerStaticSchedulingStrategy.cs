using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public interface IAssayPlannerStaticSchedulingStrategy
    {
        string Name { get; }

        string Description { get; }

        void AddToSchedule(string workcellProcessName, PlateProcess plateProcess, int plates, Schedule schedule, DateTime runStart);

        void AddToSchedule(string workcellProcessName, PlateProcess plateProcess, int plates, Schedule schedule, DateTime runStart, Dictionary<string, string> variableAssignments, Program currentProgram);

        void OptimizeSchedule(Schedule schedule);

        Schedule BuildEvents(string workcellProcessName, PlateProcess plateProcess, DateTime startTime, int index);

        Schedule BuildEvents(string workcellProcessName, PlateProcess plateProcess, DateTime startTime, int index, Dictionary<string, string> variableAssignments, Program currentProgram);
    }
}
