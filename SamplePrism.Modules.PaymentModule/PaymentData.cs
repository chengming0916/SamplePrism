using SamplePrism.Domain.Models.Tickets;

namespace SamplePrism.Modules.PaymentModule
{
    public class PaymentData
    {
        public PaymentType PaymentType { get; set; }
        public ChangePaymentType ChangePaymentType { get; set; }
        public decimal PaymentDueAmount { get; set; }
        public decimal TenderedAmount { get; set; }
    }
}