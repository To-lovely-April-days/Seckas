using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class InsertProcessOperation : Operation
    {
        public InsertProcessOperation(Process process, Process sequence, int index)
        {
            base.UndoAction = delegate
            {
                process.Delete(confirm: true);
            };
            base.DoAction = delegate
            {
                Process process2 = sequence;
                if (sequence is PoolProcess)
                {
                    process2 = sequence.Parent;
                }
                IEnumerable<Process> source = process2.SubProcesses.Concat(process2.SubProcesses.SelectMany((Process s) => s.SubProcesses));
                if (source.Any((Process p) => p.Name == process.Name && !p.MarkedForDeletion))
                {
                    if (index < 0)
                    {
                        index = 0;
                    }
                    string text = process.Name;
                    if (char.IsDigit(text[text.Length - 1]) && text[text.Length - 2] == ' ')
                    {
                        text = text.Substring(0, text.Length - 2);
                    }
                    string name = text;
                    int num = 1;
                    while (source.Any((Process p) => p.Name == name && !p.MarkedForDeletion))
                    {
                        num++;
                        name = text + " " + num;
                    }
                    process.Name = name;
                }
                sequence.SubProcesses.Insert(index, process);
                Log.LogProgramChange("Inserted process " + process.Name + " into " + sequence.GetNameWithLiniage() + " at index " + index);
            };
        }
    }
}
