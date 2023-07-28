using System.ComponentModel;
using SamplePrism.Domain.Models.Entities;
using SamplePrism.Presentation.Common;
using SamplePrism.Presentation.Common.Widgets;
using SamplePrism.Presentation.Services;
using SamplePrism.Services;

namespace SamplePrism.Modules.TicketModule.Widgets.TicketExplorer
{
    class TicketExplorerWidgetViewModel : WidgetViewModel
    {
        public TicketExplorerWidgetViewModel(Widget model, IApplicationState applicationState,
             ITicketServiceBase ticketServiceBase, IUserService userService, ICacheService cacheService)
            : base(model, applicationState)
        {
            TicketExplorerViewModel = new TicketExplorerViewModel(ticketServiceBase, userService, cacheService, applicationState);
        }

        [Browsable(false)]
        public TicketExplorerViewModel TicketExplorerViewModel { get; private set; }

        protected override object CreateSettingsObject()
        {
            return null;
        }

        public override void Refresh()
        {
            TicketExplorerViewModel.Refresh();
        }
    }
}
