using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Validates
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }

        public string Message { get; set; }

        public ValidationLevel Level { get; set; }

        public static ValidationResult Ok => new ValidationResult
        {
            IsValid = true
        };
    }
}
