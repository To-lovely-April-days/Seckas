using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    [Export]
    public class FeedbackService : IFeedbackService
    {
      // private readonly LicensingManager _licensingManager;

        public bool FeedbackIsLicensed
        {
            get
            {
                //string[] licensedComponentList = _licensingManager.LicensedComponentList;
                //if (licensedComponentList != null && licensedComponentList.Any() && licensedComponentList.FirstOrDefault((string c) => c.StartsWith("feedback")) != null)
                //{
                //    return true;
                //}
                //return false;
                return true;
            }
        }

        public FeedbackService()
        {
          //  _licensingManager = BootStrapper.GetInstance<LicensingManager>();
        }
    }
}
