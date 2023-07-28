using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using Microsoft.Practices.Prism.MefExtensions.Modularity;
using SamplePrism.Domain.Models.Tasks;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Common;
using SamplePrism.Presentation.Common.ModelBase;
using SamplePrism.Presentation.Services.Common;

namespace SamplePrism.Modules.TaskModule
{
    [ModuleExport(typeof(TaskModule))]
    public class TaskModule : ModuleBase
    {
        [ImportingConstructor]
        public TaskModule()
        {
            AddDashboardCommand<EntityCollectionViewModelBase<TaskTypeViewModel, TaskType>>(Resources.TaskType.ToPlural(), Resources.Settings, 20);
        }
    }
}
