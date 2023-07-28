using System.ComponentModel.Composition;
using System.Linq;
using SamplePrism.Domain.Models.Inventory;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Common.Commands;
using SamplePrism.Presentation.Common.ModelBase;
using SamplePrism.Presentation.Services;

namespace SamplePrism.Modules.InventoryModule
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]
    class TransactionDocumentListViewModel : EntityCollectionViewModelBase<TransactionDocumentViewModel, InventoryTransactionDocument>
    {
        private readonly IApplicationState _applicationState;

        [ImportingConstructor]
        public TransactionDocumentListViewModel(IApplicationState applicationState)
        {
            _applicationState = applicationState;
        }

        protected override bool CanAddItem(object obj)
        {
            return _applicationState.CurrentWorkPeriod != null;
        }
    }
}
