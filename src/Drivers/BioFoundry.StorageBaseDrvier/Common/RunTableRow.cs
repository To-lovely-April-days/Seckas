using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using System; 

namespace BioFoundry.StorageBaseDrvier
{
	public class RunTableRow
    {
        private RuntimeDataManager RuntimeDataManagerPrivate;

        public string Barcode { get; set; }

		public string Location { get; set; }

		public bool Canceled { get; set; }

		public bool IsSealed { get; set; }

		public bool IsLidded { get; set; }

		public bool OwnsLid { get; set; }

		public string LidLocation { get; set; }

		public string LabwareType { get; set; }

		public bool Complete { get; set; }

		public RuntimeDataManager RuntimeDataManager
		{
			get
			{
				if (this.RuntimeDataManagerPrivate == null)
				{
					this.RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
				}
				return this.RuntimeDataManagerPrivate;
			}
		}

		public RunTableRow(string tableName, string barcode)
		{
			this.Location = this.RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, "LOCATION");
			this.LidLocation = this.RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, "LID_LOCATION");
			this.LabwareType = this.RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, "LABWARE_TYPE");
			this.Canceled = this.GetBoolForTableEntry(tableName, barcode, "CANCELED", false);
			this.IsSealed = this.GetBoolForTableEntry(tableName, barcode, "IS_SEALED", false);
			this.IsLidded = this.GetBoolForTableEntry(tableName, barcode, "IS_LIDDED", false);
			this.OwnsLid = this.GetBoolForTableEntry(tableName, barcode, "OWNS_LID", false);
			this.Complete = this.GetBoolForTableEntry(tableName, barcode, "COMPLETE", false);
			if (string.IsNullOrWhiteSpace(this.LabwareType))
			{
				this.LabwareType = string.Empty;
			}
		}

		private bool GetBoolForTableEntry(string tableName, string barcode, string propertyName, bool defaultValue)
		{
			string value = this.RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, propertyName);
			if (string.IsNullOrWhiteSpace(value) || value.ToLower().Trim() == "null")
			{
				return defaultValue;
			}
			bool result = defaultValue;
			if (!bool.TryParse(value, out result))
			{
				throw new InvalidOperationException("Run Table Row: could not parse bool for '" + propertyName + "'");
			}
			return result;
		}

	}
}
