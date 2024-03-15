using SamplePrism.Domain.Models.Tasks;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SamplePrism.Persistance.Configurations
{
    internal class TaskTokenConfiguration : EntityTypeConfiguration<TaskToken>
    {
        public TaskTokenConfiguration()
        {
            HasKey(p => new { p.Id, p.TaskId });
            Property(p => p.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
        }
    }
}
