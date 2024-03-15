using SamplePrism.Domain.Models.Menus;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class MenuItemPriceConfiguration : EntityTypeConfiguration<MenuItemPrice>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;

        public MenuItemPriceConfiguration()
        {
            HasKey(p => new { p.Id, p.MenuItemPortionId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(x => x.Price).HasPrecision(precision, scale);
        }
    }
}
