using SamplePrism.Domain.Models.Accounts;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class AccountTransactionDocumentTypeConfiguration : EntityTypeConfiguration<AccountTransactionDocumentType>
    {
        public AccountTransactionDocumentTypeConfiguration()
        {
            HasMany(x => x.TransactionTypes).WithMany();
        }
    }

}
