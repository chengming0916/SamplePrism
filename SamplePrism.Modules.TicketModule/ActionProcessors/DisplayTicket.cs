using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Services;
using SamplePrism.Presentation.Services.Common;
using SamplePrism.Services.Common;

namespace SamplePrism.Modules.TicketModule.ActionProcessors
{
    [Export(typeof(IActionType))]
    class DisplayTicket : ActionType
    {
        private readonly IApplicationState _applicationState;

        [ImportingConstructor]
        public DisplayTicket(IApplicationState applicationState)
        {
            _applicationState = applicationState;
        }

        public override void Process(ActionData actionData)
        {
            var ticketId = actionData.GetAsInteger("TicketId");
            if (ticketId > 0)
                ExtensionMethods.PublishIdEvent(ticketId, EventTopicNames.DisplayTicket);
            else
            {
                if (_applicationState.IsLocked)
                    EventServiceFactory.EventService.PublishEvent(EventTopicNames.RefreshSelectedTicket);
            }
        }

        protected override object GetDefaultData()
        {
            return new { TicketId = 0 };
        }

        protected override string GetActionName()
        {
            return Resources.DisplayTicket;
        }

        protected override string GetActionKey()
        {
            return ActionNames.DisplayTicket;
        }
    }
}
