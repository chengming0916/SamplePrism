using System.ComponentModel.Composition;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Services;
using SamplePrism.Services.Common;

namespace SamplePrism.Modules.SettingsModule.ActionProcessors
{
    [Export(typeof(IActionType))]
    class SetCurrentTerminal : ActionType
    {
        private readonly IApplicationStateSetter _applicationStateSetter;

        [ImportingConstructor]
        public SetCurrentTerminal(IApplicationStateSetter applicationStateSetter)
        {
            _applicationStateSetter = applicationStateSetter;
        }

        public override void Process(ActionData actionData)
        {
            var terminalName = actionData.GetAsString("TerminalName");
            if (!string.IsNullOrEmpty(terminalName))
                _applicationStateSetter.SetCurrentTerminal(terminalName);
        }

        protected override object GetDefaultData()
        {
            return new { TerminalName = "" };
        }

        protected override string GetActionName()
        {
            return Resources.SetCurrentTerminal;
        }

        protected override string GetActionKey()
        {
            return "SetCurrentTerminal";
        }
    }
}
