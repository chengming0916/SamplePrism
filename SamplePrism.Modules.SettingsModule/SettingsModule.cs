using System.ComponentModel.Composition;
using Microsoft.Practices.Prism.MefExtensions.Modularity;
using SamplePrism.Domain.Models.Settings;
using SamplePrism.Localization.Properties;
using SamplePrism.Modules.SettingsModule.BrowserViews;
using SamplePrism.Presentation.Common;
using SamplePrism.Presentation.Common.ModelBase;
using SamplePrism.Presentation.Services.Common;

namespace SamplePrism.Modules.SettingsModule
{
    [ModuleExport(typeof(SettingsModule))]
    public class SettingsModule : ModuleBase
    {
        [ImportingConstructor]
        public SettingsModule()
        {
            AddDashboardCommand<SettingsViewModel>(Resources.LocalSettings, Resources.Settings, 20);
            AddDashboardCommand<TerminalListViewModel>(Resources.Terminals, Resources.Settings, 21);
            AddDashboardCommand<EntityCollectionViewModelBase<NumeratorViewModel, Numerator>>(Resources.Numerators, Resources.Settings, 21);
            AddDashboardCommand<EntityCollectionViewModelBase<ForeignCurrencyViewModel, ForeignCurrency>>(string.Format(Resources.List_f, Resources.Currency), Resources.Settings, 21);
            AddDashboardCommand<EntityCollectionViewModelBase<StateViewModel, State>>(Resources.State.ToPlural(), Resources.Settings, 21);
            AddDashboardCommand<ProgramSettingsViewModel>(Resources.ProgramSettings, Resources.Settings, 22);
            AddDashboardCommand<SambaPosWebsite>(Resources.SambaPosWebsite, Resources.SambaNetwork, 90);
            AddDashboardCommand<SambaPosDocumentation>(string.Format("SambaPOS {0}", Resources.Documentation), Resources.SambaNetwork, 91);
            AddDashboardCommand<SambaPosForum>(string.Format("SambaPOS {0}", Resources.Forum), Resources.SambaNetwork, 92);
            AddDashboardCommand<SambaPosDevelopment>(string.Format("SambaPOS {0}", Resources.Development), Resources.SambaNetwork, 93);
            AddDashboardCommand<SambaPosWiki>(string.Format("SambaPOS {0}", Resources.Wiki), Resources.SambaNetwork, 94);
        }
    }
}
