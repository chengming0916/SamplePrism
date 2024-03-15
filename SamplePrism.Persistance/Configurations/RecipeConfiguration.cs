using SamplePrism.Domain.Models.Inventory;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class RecipeConfiguration : EntityTypeConfiguration<Recipe>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;
        public RecipeConfiguration()
        {
            Property(x => x.FixedCost).HasPrecision(precision, scale);
        }
    }
}
