using SamplePrism.Domain.Models.Tickets;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class CalculationSelectorConfiguration : EntityTypeConfiguration<CalculationSelector>
    {
        public CalculationSelectorConfiguration()
        {
            HasMany(x => x.CalculationTypes).WithMany();
        }
    }

}
