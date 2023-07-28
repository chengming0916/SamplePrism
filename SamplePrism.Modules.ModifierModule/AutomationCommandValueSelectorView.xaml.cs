using System.ComponentModel.Composition;
using System.Windows.Controls;
using SamplePrism.Presentation.Common;

namespace SamplePrism.Modules.ModifierModule
{
    /// <summary>
    /// Interaction logic for SelectedOrdersView.xaml
    /// </summary>
    /// 
    [Export]
    public partial class AutomationCommandValueSelectorView : UserControl
    {
        [ImportingConstructor]
        public AutomationCommandValueSelectorView(AutomationCommandValueSelectorViewModel viewModel)
        {
            DataContext = viewModel;
            InitializeComponent();
        }
    }
}
