using System.ComponentModel.Composition;
using SamplePrism.Domain.Models.Tickets;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Services;
using SamplePrism.Services;
using SamplePrism.Services.Common;

namespace SamplePrism.Modules.TicketModule.ActionProcessors
{
    [Export(typeof(IActionType))]
    class PayTicket : ActionType
    {
        private readonly ITicketService _ticketService;
        private readonly ICacheService _cacheService;

        [ImportingConstructor]
        public PayTicket(ITicketService ticketService, ICacheService cacheService)
        {
            _ticketService = ticketService;
            _cacheService = cacheService;
        }

        public override void Process(ActionData actionData)
        {
            var ticket = actionData.GetDataValue<Ticket>("Ticket");

            if (ticket != null && ticket != Ticket.Empty && _ticketService.CanSettleTicket(ticket))
            {
                var paymentTypeName = actionData.GetAsString("PaymentTypeName");
                var paymentType = _cacheService.GetPaymentTypeByName(paymentTypeName);
                if (paymentType != null && ticket.RemainingAmount > 0)
                {
                    _ticketService.PayTicket(ticket, paymentType);
                }
                actionData.DataObject.RemainingAmount = 0m;
            }
        }

        protected override object GetDefaultData()
        {
            return new { PaymentTypeName = string.Empty };
        }

        protected override string GetActionName()
        {
            return Resources.PayTicket;
        }

        protected override string GetActionKey()
        {
            return "PayTicket";
        }
    }

}