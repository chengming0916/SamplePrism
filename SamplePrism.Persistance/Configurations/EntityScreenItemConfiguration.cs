using SamplePrism.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class EntityScreenItemConfiguration : EntityTypeConfiguration<EntityScreenItem>
    {
        public EntityScreenItemConfiguration()
        {
            HasKey(p => new { p.Id, p.EntityScreenId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
        }
    }
}
