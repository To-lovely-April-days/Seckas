using BioFoundry.ApplicationManager;
using Prism.Commands;
using Prism.Mvvm;
using System; 

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
	public class StackLocation : BindableBase
    {
        private int IndexPrivate; 
        private bool HasPlatePrivate;

        public int Index
		{
			get
			{
				return this.IndexPrivate;
			}
			set
			{
				SetProperty(ref IndexPrivate, value);
			}
		}

		public bool HasPlate
		{
			get
			{
				return this.HasPlatePrivate;
			}
			set
			{
				SetProperty (ref HasPlatePrivate, value);
			}
		}

		public StackViewModel Stack { get; set; }

		public XRelayCommand UpdateStackCount { get; set; }

		public string Labware
		{
			get
			{
				return this.Stack.Labware;
			}
		}

		public StackLocation()
		{
			this.UpdateStackCount = new XRelayCommand(delegate( )
			{
				this.Stack.UpdatePlateCount(this.Index);
			});
		}

	}
}
