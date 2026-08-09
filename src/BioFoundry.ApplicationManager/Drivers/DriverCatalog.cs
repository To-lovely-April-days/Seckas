using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Drivers
{
    public class DriverCatalog
    {
        private string _driversPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "\\Drivers";

        private IList<DriverModel> _drivers = new List<DriverModel>();

        private IList<DriverModel> _instruments => _drivers.Where((DriverModel d) => d.IsInstrument || d.IsDriver).ToList();

        public bool IsDependencyError => _drivers.Any((DriverModel d) => !d.IsInstrument && !d.IsDriver && d.Errors != null);

        public bool IsInstrumentError => _drivers.Any((DriverModel d) => (d.IsInstrument || d.IsDriver) && d.Errors != null);

        public string GetDependencyErrorList()
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (DriverModel item in _drivers.Where((DriverModel d) => !d.IsInstrument && !d.IsDriver))
            {
                if (item.Errors != null)
                {
                    stringBuilder.AppendLine(">>> " + item.DllName);
                    stringBuilder.AppendLine(string.Join(Environment.NewLine, item.Errors));
                    stringBuilder.AppendLine();
                }
            }
            return stringBuilder.ToString();
        }

        public string GetInstrumentErrorList()
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (DriverModel instrument in _instruments)
            {
                if (instrument.Errors != null)
                {
                    stringBuilder.AppendLine(">>> " + instrument.DllName);
                    stringBuilder.AppendLine(string.Join(Environment.NewLine, instrument.Errors));
                    stringBuilder.AppendLine();
                }
            }
            return stringBuilder.ToString();
        }

        public string GetInstrumentListString()
        {
            List<string> instrumentList = GetInstrumentList();
            return string.Join(Environment.NewLine, instrumentList);
        }

        public List<string> GetInstrumentList()
        {
            List<string> list = new List<string>();
            foreach (DriverModel instrument in _instruments)
            {
                string text = "";
                if (instrument.Errors != null)
                {
                    text = "*** ERROR *** ";
                }
                text = text + instrument.Manufacturer + " " + instrument.Name + " (" + instrument.DllName + ") " + instrument.Version;
                list.Add(text);
            }
            return list;
        }

        public void LoadDrivers()
        {
            foreach (string item in Directory.EnumerateFiles(_driversPath, "*.dll", SearchOption.TopDirectoryOnly).ToList())
            {
                if (!FileUtilities.IsNetAssembly(item))
                {
                    continue;
                }
                AssemblyCatalog assemblyCatalog = new AssemblyCatalog(item);
                DriverModel driverModel = new DriverModel(assemblyCatalog.Assembly.FullName, item);
                Assembly assembly = Assembly.LoadFrom(item);
                driverModel.Version = assembly.GetName().Version.ToString();
                try
                {
                    if (assemblyCatalog.Parts.ToList().Count > 0)
                    {
                        Instrument instrument = GetInstrument(assembly, driverModel);
                        if (instrument != null)
                        {
                            driverModel.IsInstrument = true;
                            driverModel.Manufacturer = instrument.Manufacturer;
                            driverModel.Name = instrument.Name;
                            instrument = null;
                        }
                    }
                }
                catch (ReflectionTypeLoadException ex)
                {
                    driverModel.Errors = ex.LoaderExceptions.Select((Exception e) => e.Message).Distinct().ToList();
                }
                catch (Exception ex2)
                {
                    driverModel.Errors = new List<string> { ex2.Message };
                }
                _drivers.Add(driverModel);
            }
        }

        private Instrument GetInstrument(Assembly assembly, DriverModel driverModel)
        {
            try
            {
                return Activator.CreateInstance(assembly.GetTypes().FirstOrDefault((Type t) => t.IsSubclassOf(typeof(Instrument)))) as Instrument;
            }
            catch (Exception ex)
            {
                driverModel.Errors = new List<string> { ex.Message };
            }
            return null;
        }
    }
}
