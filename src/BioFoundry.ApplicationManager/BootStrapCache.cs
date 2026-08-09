using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BioFoundry.ApplicationManager
{
    public static class BootStrapCache
    {
        private static ProgramManager ProgramManagerPrivate; 
        private static DeadlockResolutionManager DeadlockResolutionManagerPrivate; 
        private static RuntimeDataManager RuntimeDataManagerPrivate; 
        private static RuntimeConfigurationManager RuntimeConfigurationManagerPrivate; 
        private static LabwareManager LabwareManagerPrivate; 
        private static EnvironmnetVariablesManager EnvironmnetVariablesManagerPrivate; 
        private static IMessagingService MessagingServicePrivate; 
        private static InstrumentUtilizationManager InstrumentUtilizationManagerPrivate;

        private static ContentControl _DragDropContainer; 
        private static ContentControl _LayoutDragDropContainer; 
        private static ContentControl _ProcessDragDropContainer;

        public static ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public static DeadlockResolutionManager DeadlockResolutionManager
        {
            get
            {
                if (DeadlockResolutionManagerPrivate == null)
                {
                    DeadlockResolutionManagerPrivate = BootStrapper.GetInstance<DeadlockResolutionManager>();
                }
                return DeadlockResolutionManagerPrivate;
            }
        }

        public static RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        public static RuntimeConfigurationManager RuntimeConfigurationManager
        {
            get
            {
                if (RuntimeConfigurationManagerPrivate == null)
                {
                    RuntimeConfigurationManagerPrivate = BootStrapper.GetInstance<RuntimeConfigurationManager>();
                    if (ProgramManager.CurrentProgram != null)
                    {
                        RuntimeConfigurationManagerPrivate.BuildDataTable();
                    }
                }
                return RuntimeConfigurationManagerPrivate;
            }
        }

        public static LabwareManager LabwareManager
        {
            get
            {
                if (LabwareManagerPrivate == null)
                {
                    LabwareManagerPrivate = BootStrapper.GetInstance<LabwareManager>();
                }
                return LabwareManagerPrivate;
            }
        }

        public static EnvironmnetVariablesManager EnvironmnetVariablesManager
        {
            get
            {
                if (EnvironmnetVariablesManagerPrivate == null)
                {
                    EnvironmnetVariablesManagerPrivate = BootStrapper.GetInstance<EnvironmnetVariablesManager>();
                }
                return EnvironmnetVariablesManagerPrivate;
            }
        }

        public static IMessagingService MessagingService
        {
            get
            {
                if (MessagingServicePrivate == null)
                {
                    MessagingServicePrivate = BootStrapper.GetInstance<IMessagingService>();
                }
                return MessagingServicePrivate;
            }
        }

        public static InstrumentUtilizationManager InstrumentUtilizationManager
        {
            get
            {
                if (InstrumentUtilizationManagerPrivate == null)
                {
                    InstrumentUtilizationManagerPrivate = BootStrapper.GetInstance<InstrumentUtilizationManager>();
                }
                return InstrumentUtilizationManagerPrivate;
            }
        }

        public static ContentControl DragDropContainer
        {
            get
            {
                if (_DragDropContainer == null)
                {
                    _DragDropContainer = BootStrapper.GetInstance<ContentControl>("DragDropContainer");
                }
                return _DragDropContainer;
            }
        }

        public static ContentControl LayoutDragDropContainer
        {
            get
            {
                if (_LayoutDragDropContainer == null)
                {
                    _LayoutDragDropContainer = BootStrapper.GetInstance<ContentControl>("LayoutDragDropContainer");
                }
                return _LayoutDragDropContainer;
            }
        }

        public static ContentControl ProcessDragDropContainer
        {
            get
            {
                if (_ProcessDragDropContainer == null)
                {
                    _ProcessDragDropContainer = BootStrapper.GetInstance<ContentControl>("ProcessDragDropContainer");
                }
                return _ProcessDragDropContainer;
            }
        }
    }
}
