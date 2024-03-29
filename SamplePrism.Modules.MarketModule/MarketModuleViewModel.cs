using System.Collections.Generic;
using System.ComponentModel.Composition;
using SamplePrism.Domain.Models.Menus;
using SamplePrism.Presentation.Common;
using SamplePrism.Services;

namespace SamplePrism.Modules.MarketModule
{
    [Export]
    public class MarketModuleViewModel : ObservableObject
    {
        private string _activeUrl;
        public string ActiveUrl
        {
            get { return _activeUrl; }
            set { _activeUrl = value; RaisePropertyChanged(nameof(ActiveUrl)); }
        }
    }
}
