using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public class AddProcessOperation : Operation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="workflow"></param>
        /// <param name="sequence">PlateProcess</param>
        public AddProcessOperation(Process workflow, Process sequence)
        {
            base.DoAction = delegate
            {
                Process process = sequence;
                if (sequence is PoolProcess)
                {
                    process = sequence.Parent;
                }
                IEnumerable<Process> source = process.SubProcesses.Concat(process.SubProcesses.SelectMany((Process s) => s.SubProcesses));
                if (source.Any((Process p) => p.Name == workflow.Name && !p.MarkedForDeletion))
                {
                    string text = workflow.Name;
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
                    workflow.Name = name;
                }
                sequence.SubProcesses.Add(workflow);
                Log.LogProgramChange("Added process " + workflow.Name + " to " + sequence.GetNameWithLiniage());
            };
            base.UndoAction = delegate
            {
                workflow.Delete(confirm: true);
            };
        }
    }
}
