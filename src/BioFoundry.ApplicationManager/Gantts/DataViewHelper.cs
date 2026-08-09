using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class DataViewHelper
    {
        public static void InvokeCancelPlateMessage(List<Instrument> instruments, params object[] args)
        {
            try
            {
                string text = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Drivers", "BioFoundry.StorageBaseDrvier.dll");
                if (!File.Exists(text))
                {
                    Log.WriteLine("Unable to successfully execute CancelPlate operation due to Universal Storage driver missing (" + text + ")");
                    return;
                }
                Type storageWedgeInstrType = Assembly.LoadFile(text).GetTypes().FirstOrDefault((Type sp) => sp.FullName.StartsWith("BioHanlder.UniversalStorageCore.StorageWedgeInstrument"));
                Instrument instrument = instruments.FirstOrDefault((Instrument i) => i.GetType() == storageWedgeInstrType);
                if (instrument == null)
                {
                    Log.WriteLine("Unable to locate Storage Wedge Instrument");
                    return;
                }
                MethodInfo method = instrument.GetType().GetMethod("OnCancelPlate", BindingFlags.Instance | BindingFlags.NonPublic);
                if (method == null)
                {
                    Log.WriteLine("OnCancelPlate method is missing from Storage Wedge Instrument class");
                }
                else
                {
                    method.Invoke(instrument, args);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLine("CancelPlate operation failed: (" + ex.Message + ")");
            }
        }
    }
}
