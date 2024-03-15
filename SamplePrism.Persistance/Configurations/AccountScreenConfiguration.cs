using SamplePrism.Domain.Models.Accounts;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class AccountScreenConfiguration : EntityTypeConfiguration<AccountScreen>
    {
        public AccountScreenConfiguration()
        {
            Property(x => x.AutomationCommandMapData).IsMaxLength();

            HasMany(p => p.AccountScreenValues).WithRequired().HasForeignKey(x => x.AccountScreenId);
        }
    }
}