using SamplePrism.Domain.Models.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class PeriodicConsumptionItemConfiguration : EntityTypeConfiguration<PeriodicConsumptionItem>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;
        public PeriodicConsumptionItemConfiguration()
        {
            HasKey(p => new { p.Id, p.WarehouseConsumptionId, p.PeriodicConsumptionId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(x => x.InStock).HasPrecision(precision, qscale);
            Property(x => x.Added).HasPrecision(precision, qscale);
            Property(x => x.Removed).HasPrecision(precision, qscale);
            Property(x => x.Consumption).HasPrecision(precision, qscale);
            Property(x => x.PhysicalInventory).HasPrecision(precision, qscale);
            Property(x => x.Cost).HasPrecision(precision, scale);
            Property(x => x.UnitMultiplier).HasPrecision(precision, scale);
        }
    }
}
