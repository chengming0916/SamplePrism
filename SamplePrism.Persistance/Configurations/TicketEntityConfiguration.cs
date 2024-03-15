using SamplePrism.Domain.Models.Tickets;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class TicketEntityConfiguration : EntityTypeConfiguration<TicketEntity>
    {
        public TicketEntityConfiguration()
        {
            Property(x => x.EntityCustomData).IsMaxLength();
        }
    }
}