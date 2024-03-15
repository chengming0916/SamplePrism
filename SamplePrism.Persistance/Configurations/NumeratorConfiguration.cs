using SamplePrism.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class NumeratorConfiguration : EntityTypeConfiguration<Numerator>
    {
        public NumeratorConfiguration()
        {
            Property(x => x.LastUpdateTime).IsConcurrencyToken();
        }
    }
}
