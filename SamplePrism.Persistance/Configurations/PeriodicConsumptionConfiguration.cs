using SamplePrism.Domain.Models.Inventory;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class PeriodicConsumptionConfiguration : EntityTypeConfiguration<PeriodicConsumption>
    {
        public PeriodicConsumptionConfiguration()
        {
            HasMany(p => p.WarehouseConsumptions).WithRequired().HasForeignKey(x => x.PeriodicConsumptionId);
        }
    }

}
