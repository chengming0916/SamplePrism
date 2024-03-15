using SamplePrism.Domain.Models.Menus;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class ScreenMenuCategoryConfiguration : EntityTypeConfiguration<ScreenMenuCategory>
    {
        public ScreenMenuCategoryConfiguration()
        {
            Property(x => x.SubButtonColorDef).IsMaxLength();
        }
    }
}