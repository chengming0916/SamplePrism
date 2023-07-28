using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using SamplePrism.Presentation.Common.Commands;
using SamplePrism.Presentation.Common.ModelBase;
using SamplePrism.Presentation.Common.Services;

namespace SamplePrism.Modules.ManagementModule
{
    [Export]
    public class ManagementViewModel : ModelListViewModelBase
    {
        public ObservableCollection<DashboardCommandCategory> CategoryView
        {
            get
            {
                var result = new ObservableCollection<DashboardCommandCategory>(
                     PresentationServices.DashboardCommandCategories.OrderBy(x => x.Order));
                return result;
            }
        }

        protected override string GetHeaderInfo()
        {
            return "Dashboard";
        }

        public void Refresh()
        {
            RaisePropertyChanged(() => CategoryView);
        }
    }
}
