using SamplePrism.Domain.Models.Menus;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class MenuItemPortionConfiguration : EntityTypeConfiguration<MenuItemPortion>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;

        public MenuItemPortionConfiguration()
        {
            Ignore(p => p.Price);

            HasMany(p => p.Prices).WithRequired().HasForeignKey(x => x.MenuItemPortionId);
        }
    }
}
