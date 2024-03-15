using SamplePrism.Domain.Models.Automation;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    class AppActionConfiguration : EntityTypeConfiguration<AppAction>
    {
        public AppActionConfiguration()
        {
            Property(x => x.Parameter).IsMaxLength();
        }
    }
}
