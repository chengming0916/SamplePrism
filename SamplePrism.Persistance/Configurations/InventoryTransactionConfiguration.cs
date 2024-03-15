using SamplePrism.Domain.Models.Inventory;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class InventoryTransactionConfiguration : EntityTypeConfiguration<InventoryTransaction>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;

        public InventoryTransactionConfiguration()
        {
            Property(x => x.Price).HasPrecision(precision, scale);
            Property(x => x.Quantity).HasPrecision(precision, qscale);
        }
    }
}
