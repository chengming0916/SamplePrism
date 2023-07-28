using System.ComponentModel.Composition;
using SamplePrism.Domain.Models.Tickets;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Services;
using SamplePrism.Services.Common;

namespace SamplePrism.Modules.TicketModule.ActionProcessors
{
    [Export(typeof(IActionType))]
    class AddTicketLog : ActionType
    {
        private readonly IApplicationState _applicationState;

        [ImportingConstructor]
        public AddTicketLog(IApplicationState applicationState)
        {
            _applicationState = applicationState;
        }

        public override void Process(ActionData actionData)
        {
            var ticket = actionData.GetDataValue<Ticket>("Ticket");
            if (ticket != null)
            {
                var category = actionData.GetAsString("Category");
                var log = actionData.GetAsString("Log");
                if (!string.IsNullOrEmpty(log))
                {
                    ticket.AddLog(_applicationState.CurrentLoggedInUser.Name, category, log);
                }
            }
        }

        protected override object GetDefaultData()
        {
            return new { Category = "", Log = "" };
        }

        protected override string GetActionName()
        {
            return Resources.AddTicketLog;
        }

        protected override string GetActionKey()
        {
            return "AddTicketLog";
        }
    }
}
