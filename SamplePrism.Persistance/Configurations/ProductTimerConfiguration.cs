using SamplePrism.Domain.Models.Menus;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class ProductTimerConfiguration : EntityTypeConfiguration<ProductTimer>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;

        public ProductTimerConfiguration()
        {
            Property(x => x.PriceDuration).HasPrecision(precision, scale);
            Property(x => x.MinTime).HasPrecision(precision, scale);
            Property(x => x.TimeRounding).HasPrecision(precision, scale);
        }
    }
}
