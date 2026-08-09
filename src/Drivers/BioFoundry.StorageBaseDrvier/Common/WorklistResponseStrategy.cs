using System;

namespace BioFoundry.StorageBaseDrvier
{
	public enum WorklistResponseStrategy
	{
		Error,
		Reshuffle,
		NextAvailable,
		Wait
	}
}
