using SamplePrism.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class EntityScreenConfiguration : EntityTypeConfiguration<EntityScreen>
    {
        public EntityScreenConfiguration()
        {
            HasMany(p => p.ScreenItems).WithRequired().HasForeignKey(x => x.EntityScreenId);
        }
    }
}
