using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Services.Common;
using SamplePrism.Services;
using SamplePrism.Services.Common;

namespace SamplePrism.Modules.AutomationModule.ActionProcessors
{
    [Export(typeof(IActionType))]
    class ExecuteScript : ActionType
    {
        private readonly IExpressionService _expressionService;

        [ImportingConstructor]
        public ExecuteScript(IExpressionService expressionService)
        {
            _expressionService = expressionService;
        }

        public override void Process(ActionData actionData)
        {
            var script = actionData.GetAsString("ScriptName");
            if (!string.IsNullOrEmpty(script))
            {
                _expressionService.EvalCommand(script, "", actionData.DataObject, true);
            }
        }

        protected override object GetDefaultData()
        {
            return new { ScriptName = "" };
        }

        protected override string GetActionName()
        {
            return Resources.ExecuteScript;
        }

        protected override string GetActionKey()
        {
            return ActionNames.ExecuteScript;
        }
    }
}
