using SamplePrism.Domain.Models.Tickets;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class OrderTagConfiguration : EntityTypeConfiguration<OrderTag>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;
        public OrderTagConfiguration()
        {
            Property(x => x.Price).HasPrecision(precision, scale);
        }
    }
}
