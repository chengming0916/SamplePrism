using System.ComponentModel.Composition;
using SamplePrism.Domain.Models.Tickets;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Services.Common;
using SamplePrism.Services.Common;

namespace SamplePrism.Modules.TicketModule.ActionProcessors
{
    [Export(typeof(IActionType))]
    class MarkTicketAsClosed : ActionType
    {
        public override void Process(ActionData actionData)
        {
            var ticket = actionData.GetDataValue<Ticket>("Ticket");
            if (ticket != null) ticket.Close();
        }

        protected override object GetDefaultData()
        {
            return new object();
        }

        protected override string GetActionName()
        {
            return Resources.MarkTicketAsClosed;
        }

        protected override string GetActionKey()
        {
            return ActionNames.MarkTicketAsClosed;
        }
    }
}
