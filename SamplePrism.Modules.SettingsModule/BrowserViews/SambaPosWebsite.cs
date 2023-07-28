using System;
using System.Linq;
using SamplePrism.Localization.Properties;

namespace SamplePrism.Modules.SettingsModule.BrowserViews
{
    class SambaPosWebsite : BrowserViewModel
    {
        public SambaPosWebsite()
        {
            Header = string.Format("SambaPOS {0}", Resources.Website);
            Url = "http://www.sambapos.com";
        }
    }
}
