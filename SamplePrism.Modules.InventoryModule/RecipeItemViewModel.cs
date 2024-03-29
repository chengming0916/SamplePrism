using System.Collections.Generic;
using SamplePrism.Domain.Models.Inventory;
using SamplePrism.Infrastructure.Data;
using SamplePrism.Presentation.Common;
using SamplePrism.Presentation.Services;
using SamplePrism.Localization.Properties;

namespace SamplePrism.Modules.InventoryModule
{
    class RecipeItemViewModel : ObservableObject
    {
        private readonly IWorkspace _workspace;
        private readonly IInventoryService _inventoryService;

        public RecipeItemViewModel(RecipeItem model, IWorkspace workspace, IInventoryService inventoryService)
        {
            Model = model;
            _workspace = workspace;
            _inventoryService = inventoryService;
        }

        public RecipeItem Model { get; set; }
        public InventoryItem InventoryItem { get { return Model.InventoryItem; } set { Model.InventoryItem = value; } }

        private IEnumerable<string> _inventoryItemNames;
        public IEnumerable<string> InventoryItemNames
        {
            get { return _inventoryItemNames ?? (_inventoryItemNames = _inventoryService.GetInventoryItemNames()); }
        }

        public string Name
        {
            get
            {
                return Model.InventoryItem != null ? Model.InventoryItem.Name : string.Format("- {0} -", Resources.Select);
            }
            set
            {
                UpdateInventoryItem(value);
                RaisePropertyChanged(nameof(Name));
                RaisePropertyChanged(nameof(UnitName));
            }
        }

        public string UnitName
        {
            get
            {
                return Model.InventoryItem != null ? Model.InventoryItem.BaseUnit : "";
            }
        }

        public decimal Quantity
        {
            get { return Model.Quantity; }
            set
            {
                Model.Quantity = value;
                RaisePropertyChanged(nameof(Quantity));
            }
        }

        private void UpdateInventoryItem(string value)
        {
            var i = _workspace.Single<InventoryItem>(x => x.Name.ToLower() == value.ToLower());
            InventoryItem = i;
        }
    }
}
