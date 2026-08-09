using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    public interface IFeedbackService
    {
        bool FeedbackIsLicensed { get; }
    }
}
