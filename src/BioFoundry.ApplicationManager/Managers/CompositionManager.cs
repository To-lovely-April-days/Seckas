using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export(typeof(CompositionManager))]
    [Export(typeof(IService))]
    public class CompositionManager : IPartImportsSatisfiedNotification, IService, IDisposable
    {
        [Import]
        private IMessagingService MessagingService;

        [Import]
        private ProgramManager ProgramManager;

        public void OnAddOrRemoveInstrument()
        {
            try
            {
                BuildTeachPoints();
            }
            catch (Exception ex)
            {
                Log.LogError("CompositionManager", "CompositionManager", "Error building teach points: " + ex.Message);
                Log.LogException(ex, "CompositionManager");
            }
            try
            {
                BuildSequences();
            }
            catch (Exception ex2)
            {
                Log.LogError("CompositionManager", "CompositionManager", "Error building sequences: " + ex2.Message);
                Log.LogException(ex2, "CompositionManager");
            }
            try
            {
                BuildProcedures();
            }
            catch (Exception ex3)
            {
                Log.LogError("CompositionManager", "CompositionManager", "Error building procedures: " + ex3.Message);
                Log.LogException(ex3, "CompositionManager");
            }
            try
            {
                BuildVariables();
            }
            catch (Exception ex4)
            {
                Log.LogError("CompositionManager", "CompositionManager", "Error building variables: " + ex4.Message);
                Log.LogException(ex4, "CompositionManager");
            }
            try
            {
                BuildDataTables();
            }
            catch (Exception ex5)
            {
                Log.LogError("CompositionManager", "CompositionManager", "Error building data tables: " + ex5.Message);
                Log.LogException(ex5, "CompositionManager");
            }
        }

        public void BuildSequences()
        {
            if (!ProgramManager.CurrentProgram.AutoGenerateSequences)
            {
                return;
            }
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                IEnumerable<IRobot> source = from IRobotInstrument ri in ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument)
                                             select ri.Robot;
                IRobot robot = source.FirstOrDefault((IRobot r) => r.Name == instrument.DesignatedRobot);
                if (robot == null && source.Any())
                {
                    robot = source.FirstOrDefault();
                }
                if (robot == null)
                {
                    continue;
                }
                foreach (Sequence sequence in instrument.BuildSequences(robot.Sequences))
                {
                    if (!robot.Sequences.Any((Sequence s) => s.Name == sequence.Name))
                    {
                        robot.Sequences.Add(sequence);
                    }
                }
            }
        }

        public void BuildVariables()
        {
            if (!ProgramManager.CurrentProgram.AutoGenerateVariables)
            {
                return;
            }
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                if ((from IRobotInstrument ri in ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument)
                     select ri.Robot).FirstOrDefault() != null)
                {
                    instrument.BuildVariables(ProgramManager.CurrentProgram, ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument).Cast<IRobotInstrument>().First());
                }
            }
        }

        public void BuildDataTables()
        {
            RuntimeDataManager instance = BootStrapper.GetInstance<RuntimeDataManager>();
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                instrument.BuildDataTables(ProgramManager.CurrentProgram, instance);
            }
        }

        public void BuildProcedures()
        {
            if (!ProgramManager.CurrentProgram.AutoGenerateProcedures)
            {
                return;
            }
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                IEnumerable<IRobot> source = from IRobotInstrument ri in ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument)
                                             select ri.Robot;
                IRobot robot = source.FirstOrDefault((IRobot r) => r.Name == instrument.DesignatedRobot);
                if (robot == null && source.Any())
                {
                    robot = source.FirstOrDefault();
                }
                if (robot == null)
                {
                    continue;
                }
                foreach (Procedure item in instrument.BuildProcedures(ProgramManager.CurrentProgram, ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument).Cast<IRobotInstrument>().First()))
                {
                    _ = item;
                }
            }
            ProgramManager.CurrentProgram.Procedures.Sort((Procedure p) => p.Title);
        }

        public void BuildTeachPoints()
        {
            if (!ProgramManager.CurrentProgram.AutoGenerateTeachPoints)
            {
                return;
            }
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                instrument.BuildTeachPoints(delegate (string t)
                {
                    TeachPointBuilder(t, instrument);
                });
            }
        }

        public void BuildTeachPoints(Instrument instrument)
        {
            instrument.BuildTeachPoints(delegate (string t)
            {
                TeachPointBuilder(t, instrument);
            });
        }

        public void OnImportsSatisfied()
        {
            MessagingService.Subscribe<InsturmentAddOrRemoveMessage>(delegate
            {
                OnAddOrRemoveInstrument();
            });
        }

        private void TeachPointBuilder(string name, Instrument instrument)
        {
            IEnumerable<IRobot> source = from IRobotInstrument ri in ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument)
                                         select ri.Robot;
            IRobot robot = source.FirstOrDefault((IRobot r) => r.Name == instrument.DesignatedRobot);
            if (robot == null && source.Any())
            {
                robot = source.FirstOrDefault();
            }
            if (robot == null)
            {
                return;
            }
            if (name != string.Empty)
            {
                if (robot.Locations != null && !robot.Locations.Any((Location t) => t.Name == name))
                {
                    robot.Locations.Insert(0, new JointLocation(name));
                }
            }
            else if (robot.Locations != null && robot.Locations.Count > 0 && robot.Locations[0].Name != string.Empty)
            {
                robot.Locations.Insert(0, new JointLocation(name));
            }
        }

        public void Intitialize()
        {
            Type typeFromHandle = typeof(DataTableDescription);
            BootStrapper.GetInstance<ViewProvider>().
                RegisterViewBuilder(typeFromHandle.ToString(), (ViewContext v, object c) => (v == ViewContext.Properties) ? ((object)new DataTablePropertiesView
            {
                DataContext = c
            }) : ((object)(c as DataTableDescription).Name));
        }

        public void Dispose()
        {
        }
    }
}
