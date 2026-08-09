using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Validates
{
    [Export(typeof(ValidationRule<Process>))]
    internal class NoDuplicateProcessNamesRule : ValidationRule<Process>
    {
        public override ValidationResult Validate(Process validatable)
        {
            if (validatable is PlateProcess)
            {
                IEnumerable<string> enumerable = from s in validatable.SubProcesses.Concat(validatable.SubProcesses.SelectMany((Process s) => s.SubProcesses))
                                                 where !(s is WorkflowProcess)
                                                 select s into g
                                                 group g by g.Name into g
                                                 where g.Count() > 1
                                                 select g.Key;
                if (enumerable.Any())
                {
                    ValidationResult validationResult = new ValidationResult();
                    validationResult.IsValid = false;
                    validationResult.Level = ValidationLevel.Error;
                    validationResult.Message = "It is not valid to have multiple instrument or workflow processes with duplicate names in the same plate process (" + validatable.Name + "): " + string.Join(", ", enumerable) + " found more than once.";
                    return validationResult;
                }
            }
            return new ValidationResult
            {
                IsValid = true,
                Level = ValidationLevel.Okay
            };
        }
    }
}
