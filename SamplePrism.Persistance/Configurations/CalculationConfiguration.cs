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
    internal class CalculationConfiguration : EntityTypeConfiguration<Calculation>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;

        public CalculationConfiguration()
        {
            HasKey(p => new { p.Id, p.TicketId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(x => x.Amount).HasPrecision(precision, scale);
            Property(x => x.CalculationAmount).HasPrecision(precision, scale);
        }
    }
}
