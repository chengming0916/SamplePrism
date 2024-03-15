using SamplePrism.Domain.Models.Settings;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class PrinterConfiguration : EntityTypeConfiguration<Printer>
    {
        public PrinterConfiguration()
        {
            Property(x => x.CustomPrinterData).IsMaxLength();
        }
    }
}