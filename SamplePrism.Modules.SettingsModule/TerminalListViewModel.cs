using System.ComponentModel.Composition;
using SamplePrism.Domain.Models.Settings;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Common.ModelBase;

namespace SamplePrism.Modules.SettingsModule
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]
    public class TerminalListViewModel : EntityCollectionViewModelBase<TerminalViewModel, Terminal>
    {
        protected override string CanDeleteItem(Terminal model)
        {
            var count = Workspace.Count<Terminal>();
            if (count == 1) return Resources.DeleteErrorShouldHaveAtLeastOneTerminal;
            return base.CanDeleteItem(model);
        }
    }
}
