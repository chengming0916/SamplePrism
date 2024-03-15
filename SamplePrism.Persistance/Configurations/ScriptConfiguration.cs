using SamplePrism.Domain.Models.Automation;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class ScriptConfiguration : EntityTypeConfiguration<Script>
    {
        public ScriptConfiguration()
        {
            //HasKey().ToTable("");
            Property(x => x.Code).IsMaxLength();
        }
    }
}
