using SamplePrism.Domain.Models.Automation;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class AppRuleConfiguration : EntityTypeConfiguration<AppRule>
    {
        public AppRuleConfiguration()
        {
            Property(x => x.EventConstraints).IsMaxLength();
            Property(x => x.RuleConstraints).IsMaxLength();
        }
    }
}