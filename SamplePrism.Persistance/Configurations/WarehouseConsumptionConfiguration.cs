using SamplePrism.Domain.Models.Inventory;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class WarehouseConsumptionConfiguration : EntityTypeConfiguration<WarehouseConsumption>
    {
        public WarehouseConsumptionConfiguration()
        {
            HasKey(p => new
            {
                p.Id,
                p.PeriodicConsumptionId
            });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasMany(p => p.PeriodicConsumptionItems).WithRequired().HasForeignKey(x => new
            {
                x.PeriodicConsumptionId,
                x.WarehouseConsumptionId
            });

            HasMany(p => p.CostItems).WithRequired().HasForeignKey(x => new
            {
                x.PeriodicConsumptionId,
                x.WarehouseConsumptionId
            });

            HasMany(p => p.PeriodicConsumptionItems).WithRequired().HasForeignKey(x => new
            {
                x.PeriodicConsumptionId,
                x.WarehouseConsumptionId
            });
        }
    }

}
