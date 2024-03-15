using SamplePrism.Domain.Models.Tasks;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class TaskTypeConfiguration : EntityTypeConfiguration<TaskType>
    {
        public TaskTypeConfiguration()
        {
            HasMany(p => p.TaskCustomFields).WithRequired().HasForeignKey(x => x.TaskTypeId);
        }
    }
}
