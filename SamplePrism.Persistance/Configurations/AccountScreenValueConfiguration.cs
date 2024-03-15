using SamplePrism.Domain.Models.Accounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class AccountScreenValueConfiguration : EntityTypeConfiguration<AccountScreenValue>
    {
        public AccountScreenValueConfiguration()
        {
            HasKey(p => new { p.Id, p.AccountScreenId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
        }
    }
}
