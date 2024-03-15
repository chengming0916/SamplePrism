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
    internal class AccountTransactionConfiguration : EntityTypeConfiguration<AccountTransaction>
    {
        const int qscale = 3;
        const int scale = 2;
        const int precision = 16;

        public AccountTransactionConfiguration()
        {
            Ignore(p => p.SourceTransactionValue);
            Ignore(p => p.TargetTransactionValue);
            HasKey(p => new { p.Id, p.AccountTransactionDocumentId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(x => x.Amount).HasPrecision(precision, scale);
            Property(x => x.ExchangeRate).HasPrecision(precision, scale);

            HasMany(p => p.AccountTransactionValues).WithRequired()
                .HasForeignKey(x => new { x.AccountTransactionId, x.AccountTransactionDocumentId });
        }
    }
}
