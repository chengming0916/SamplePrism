using SamplePrism.Domain.Models.Tickets;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class TicketTypeConfiguration : EntityTypeConfiguration<TicketType>
    {
        public TicketTypeConfiguration()
        {
            HasMany(p => p.EntityTypeAssignments).WithRequired().HasForeignKey(x => x.TicketTypeId);
            HasMany(p => p.MenuAssignments).WithRequired().HasForeignKey(x => x.TicketTypeId);
        }
    }
}
