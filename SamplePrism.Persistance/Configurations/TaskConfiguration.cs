using SamplePrism.Domain.Models.Tickets;
using System.Data.Entity.ModelConfiguration;

namespace SamplePrism.Persistance.Configurations
{
    internal class TaskConfiguration : EntityTypeConfiguration<SamplePrism.Domain.Models.Tasks.Task>
    {
        public TaskConfiguration()
        {
            Property(x => x.CustomData).IsMaxLength();

            HasMany(p => p.TaskTokens).WithRequired().HasForeignKey(x => x.TaskId);
        }
    }
}