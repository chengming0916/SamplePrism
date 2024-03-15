using SamplePrism.Domain.Models.Tickets;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class OrderConfiguration : EntityTypeConfiguration<Order>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;
        public OrderConfiguration()
        {
            Ignore(p => p.IsSelected);
            HasKey(p => new { p.Id, p.TicketId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(x => x.OrderTags).IsMaxLength();
            Property(x => x.OrderStates).IsMaxLength();
            Property(x => x.Taxes).IsMaxLength();

            Property(x => x.Quantity).HasPrecision(precision, qscale);
            Property(x => x.Price).HasPrecision(precision, scale);
        }
    }
}