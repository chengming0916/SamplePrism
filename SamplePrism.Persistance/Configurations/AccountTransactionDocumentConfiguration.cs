using SamplePrism.Domain.Models.Accounts;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class AccountTransactionDocumentConfiguration : EntityTypeConfiguration<AccountTransactionDocument>
    {
        public AccountTransactionDocumentConfiguration()
        {

            HasMany(p => p.AccountTransactions).WithRequired().HasForeignKey(x => x.AccountTransactionDocumentId);
        }
    }
}
