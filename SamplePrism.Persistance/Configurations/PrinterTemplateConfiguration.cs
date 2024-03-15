using SamplePrism.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class PrinterTemplateConfiguration : EntityTypeConfiguration<PrinterTemplate>
    {
        public PrinterTemplateConfiguration()
        {
            Property(x => x.Template).IsMaxLength();
        }
    }
}
