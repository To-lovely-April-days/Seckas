using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Validates
{
    public class ValidationRule<T>
    {
        public Func<T, ValidationResult> ValidationAction { get; set; }

        public virtual ValidationResult Validate(T validatable)
        {
            if (ValidationAction != null)
            {
                return ValidationAction(validatable);
            }
            throw new NotImplementedException();
        }
    }
}
