using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace BioFoundry.ApplicationManager.Drivers
{
    public class InstalledDriver
    {
        public string Manufacturer { get; set; }

        public string Name { get; set; }

        public string Version { get; set; }

        public string Location { get; set; }

        public InstalledDriver()
        {
        }

        public InstalledDriver(Instrument instrument)
        {
            Manufacturer = instrument.Manufacturer;
            Name = instrument.Name;
            Version = instrument.GetAssemblyVersion();
            Location = Assembly.GetAssembly(instrument.GetType()).Location;
        }

        public static InstalledDriver[] RequiredProgramDrivers(string programFile)
        {
            List<InstalledDriver> list = new List<InstalledDriver>();
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(programFile);
            XmlNodeList xmlNodeList = xmlDocument.SelectSingleNode("Program").SelectSingleNode("InstrumentInstances").SelectNodes("InstrumentInstance");
            InstalledDriver[] source = (from i in BootStrapper.GetInstances<Instrument>()
                                        select new InstalledDriver(i)).ToArray();
            foreach (XmlNode node in xmlNodeList)
            {
                InstalledDriver installedDriver = source.FirstOrDefault((InstalledDriver i) => i.Name == node.Attributes?["InstrumentName"].Value);
                list.Add(new InstalledDriver
                {
                    Manufacturer = (node.Attributes?["Manufacturer"]?.Value ?? installedDriver.Manufacturer),
                    Name = node.Attributes?["InstrumentName"]?.Value,
                    Version = (node.Attributes?["AssemblyVersion"]?.Value ?? installedDriver.Version),
                    Location = (node.Attributes?["BackgroundImageLocation"]?.Value ?? installedDriver.Location)
                });
            }
            return list.ToArray();
        }
    }
}
