using System;
using SamplePrism.Domain.Models.Settings;
using SamplePrism.Localization;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Common.ModelBase;

namespace SamplePrism.Modules.SettingsModule
{
    public class NumeratorViewModel : EntityViewModelBase<Numerator>
    {
        [LocalizedDisplayName("Name")]
        public string NumeratorName
        {
            get { return Model.Name; }
            set { Model.Name = value; }
        }

        [LocalizedDisplayName("NumberFormat")]
        public string NumberFormat
        {
            get { return Model.NumberFormat; }
            set { Model.NumberFormat = value; }
        }

        public override Type GetViewType()
        {
            return typeof(GenericEntityView);
        }

        public override string GetModelTypeString()
        {
            return Resources.Numerator;
        }
    }
}
