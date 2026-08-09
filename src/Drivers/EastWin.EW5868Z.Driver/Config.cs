using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace East.WinEW5868Z.Driver
{
    public class Config
    {
        [JsonPropertyName("ExpFile")]
        public List<ExpFile> ExpFiles { get; set; }

        public class ExpFile
        { 
            public string ExpName { get; set; }
            [JsonPropertyName("ExpProgram")]
            public ExpProgram expProgram { get; set; }
            public class ExpProgram 
            {
                [JsonPropertyName("ProgramData")]
                public ProgramData programData { get; set; }
                [JsonPropertyName("ProgramSetting")]
                public ProgramSetting setting { get; set; }
                public class ProgramData 
                { 
                    public string Name { get; set; }
                    [JsonPropertyName("ProgramCycle")]
                    public List<ProgramCycle> ProgramCycles { get; set; }
                    [JsonPropertyName("ProgramItem")]
                    public List<ProgramItem> programItems { get; set; }
                    public class ProgramCycle
                    {
                        public int CycleStart { get; set; }
                        public int CycleEnd{ get; set; }
                        public int CycleCount { get; set; }
                    }

                    public class ProgramItem
                    {
                      public string GUID { get; set; }
                        public int programType { get; set; }
                        public decimal RampRate { get; set; }
                        public decimal Temp { get; set; }
                        public int Time { get; set; }
                        public bool IsMaxTime { get; set; } 
                        
                        public decimal TempChange { get; set; }
                        
                        public decimal TimeChange { get; set; }
             
             
          
         
                    
                    }
                }

                public class ProgramSetting
                { 
                    public decimal HeatedLidTemp { get; set; }

                    public decimal Volume { get; set; }

                    public bool Block { get; set; }
                }

            }
        }
       
       
      
        public string Version { get; set; }
    }
}
