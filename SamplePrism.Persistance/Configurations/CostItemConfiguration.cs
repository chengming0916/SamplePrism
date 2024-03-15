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
    internal class CostItemConfiguration : EntityTypeConfiguration<CostItem>
    {
        private const int qscale = 3;
        private const int scale = 2;
        private const int precision = 16;

        public CostItemConfiguration()
        {
            HasKey(p => new { p.Id, p.WarehouseConsumptionId, p.PeriodicConsumptionId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.Quantity).HasPrecision(precision, qscale);
            Property(x => x.CostPrediction).HasPrecision(precision, scale);
            Property(x => x.Cost).HasPrecision(precision, scale);
        }
    }
}