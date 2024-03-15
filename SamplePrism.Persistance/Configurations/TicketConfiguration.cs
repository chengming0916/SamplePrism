using SamplePrism.Domain.Models.Tickets;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class TicketConfiguration : EntityTypeConfiguration<Ticket>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;

        public TicketConfiguration()
        {
            Property(x => x.TicketTags).IsMaxLength();
            Property(x => x.TicketStates).IsMaxLength();
            Property(x => x.Note).IsMaxLength();
            Property(x => x.TicketLogs).IsMaxLength();

            Property(x => x.RemainingAmount).HasPrecision(precision, scale);
            Property(x => x.TotalAmount).HasPrecision(precision, scale);

            HasMany(p => p.PaidItems).WithRequired().HasForeignKey(x => x.TicketId);

            HasMany(p => p.Payments).WithRequired().HasForeignKey(x => x.TicketId);

            HasMany(p => p.Calculations).WithRequired().HasForeignKey(x => x.TicketId);

            HasMany(p => p.ChangePayments).WithRequired().HasForeignKey(x => x.TicketId);

            HasMany(p => p.Orders).WithRequired().HasForeignKey(x => x.TicketId);
        }
    }
}
