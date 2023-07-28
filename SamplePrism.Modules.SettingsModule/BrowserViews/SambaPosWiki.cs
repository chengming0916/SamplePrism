using SamplePrism.Localization.Properties;

namespace SamplePrism.Modules.SettingsModule.BrowserViews
{
    class SambaPosWiki : BrowserViewModel
    {
        public SambaPosWiki()
        {
            Header = string.Format("SamplePrism {0}", Resources.Wiki);
            Url = "http://www.sambapos.com/wiki/";
        }
    }
}
