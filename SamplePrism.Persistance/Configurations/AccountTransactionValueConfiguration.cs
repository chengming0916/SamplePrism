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
    internal class AccountTransactionValueConfiguration : EntityTypeConfiguration<AccountTransactionValue>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;

        public AccountTransactionValueConfiguration()
        {
            HasKey(p => new { p.Id, p.AccountTransactionId, p.AccountTransactionDocumentId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(x => x.Debit).HasPrecision(precision, scale);
            Property(x => x.Credit).HasPrecision(precision, scale);
            Property(x => x.Exchange).HasPrecision(precision, scale);
        }
    }
}
