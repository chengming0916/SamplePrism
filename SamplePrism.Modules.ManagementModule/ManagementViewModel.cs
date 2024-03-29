using System.Collections;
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

        private DashboardCommandCategory m_selectedCategory;
        public DashboardCommandCategory SelectedCategory
        {
            get { return m_selectedCategory; }
            set
            {
                m_selectedCategory = value;
                if (m_selectedCategory != null)
                {
                    if (Views.Count > 0) { Views.Clear(); }
                    foreach (var item in m_selectedCategory.Commands)
                    {
                        item.Execute(null);
                    }
                }
            }
        }

        protected override string GetHeaderInfo()
        {
            return "Dashboard";
        }

        public void Refresh()
        {
            RaisePropertyChanged(nameof(CategoryView));
        }
    }
}
