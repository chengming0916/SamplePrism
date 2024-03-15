using SamplePrism.Domain.Models.Tickets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class EntityTypeAssignmentConfiguration : EntityTypeConfiguration<EntityTypeAssignment>
    {
        public EntityTypeAssignmentConfiguration()
        {
            HasKey(p => new { p.Id, p.TicketTypeId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
        }
    }
}
