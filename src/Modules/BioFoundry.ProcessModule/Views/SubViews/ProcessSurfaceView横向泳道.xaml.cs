using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using System.Windows.Input;

namespace BioFoundry.ProcessModule.Views
{
    [Export]
    public partial class ProcessSurfaceView : UserControl
    {
        public ProcessSurfaceView()
        {
            if (BootStrapper.HasBeenInitialized)
            {
                MessagingService = BootStrapCache.MessagingService;
                ConfigurationManager = BootStrapCache.ProgramManager.GlobalConfigurationManager;
            }
            InitializeComponent();
            OnImportsSatisfied();
        }

        private IMessagingService MessagingService;

        private static double ProcessExpanderWidthBase = 270.0;

        private static double DescriptionTileWidthBase = 227.5;

        private static double DescriptionTileHeightBase = 72.5;

        private double ProcessExpanderWidthPrivate;

        private double DescriptionTileWidthPrivate;

        private double DescriptionTileHeightPrivate;

        public ConfigurationManager ConfigurationManager { get; set; }

        public double ProcessExpanderWidth
        {
            get
            {
                return ProcessExpanderWidthPrivate;
            }
            set
            {
                if (ProcessExpanderWidthPrivate != value)
                {
                    ProcessExpanderWidthPrivate = value;
                    OnPropertyChanged("ProcessExpanderWidth");
                }
            }
        }

        public double DescriptionTileWidth
        {
            get
            {
                return DescriptionTileWidthPrivate;
            }
            set
            {
                if (DescriptionTileWidthPrivate != value)
                {
                    DescriptionTileWidthPrivate = value;
                    OnPropertyChanged("DescriptionTileWidth");
                }
            }
        }

        public double DescriptionTileHeight
        {
            get
            {
                return DescriptionTileHeightPrivate;
            }
            set
            {
                if (DescriptionTileHeightPrivate != value)
                {
                    DescriptionTileHeightPrivate = value;
                    OnPropertyChanged("DescriptionTileHeight");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;


        public void OnImportsSatisfied()
        {
            double num = 1.0;
            ProcessExpanderWidth = num * ProcessExpanderWidthBase;
            DescriptionTileWidth = num * DescriptionTileWidthBase;
            DescriptionTileHeight = num * DescriptionTileHeightBase;
            //MessagingService.Subscribe(delegate (ViewSettingsChangedMessage m)
            //{
            //    ProcessExpanderWidth = m.ProcessDesignerScale * ProcessExpanderWidthBase;
            //    DescriptionTileWidth = m.ProcessDesignerScale * DescriptionTileWidthBase;
            //    DescriptionTileHeight = m.ProcessDesignerScale * DescriptionTileHeightBase;
            //});
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Grid grid = sender as Grid;
            BootStrapper.GetInstance<SelectionManager>().Select(this, grid.Tag);
        }



    }
}
