using System;
using System.ComponentModel.Composition;
using SamplePrism.Domain.Models.Inventory;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Common.ModelBase;

namespace SamplePrism.Modules.InventoryModule
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]
    class WarehouseTypeViewModel : EntityViewModelBase<WarehouseType>
    {
        public override Type GetViewType()
        {
            return typeof(WarehouseTypeView);
        }

        public override string GetModelTypeString()
        {
            return Resources.WarehouseType;
        }
    }
}
