using System;
using System.Linq;
using SamplePrism.Localization.Properties;

namespace SamplePrism.Modules.SettingsModule.BrowserViews
{
    class SambaPosDevelopment : BrowserViewModel
    {
        public SambaPosDevelopment()
        {
            Header = string.Format("SambaPOS {0}", Resources.Development);
            Url = "https://github.com/emreeren/SambaPOS-3";
        }
    }
}
