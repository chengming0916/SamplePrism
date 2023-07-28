using System.ComponentModel.Composition;
using SamplePrism.Domain.Models.Accounts;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Services;
using SamplePrism.Services;
using SamplePrism.Services.Common;

namespace SamplePrism.Modules.AccountModule.ActionProcessors
{
    [Export(typeof(IActionType))]
    class PrintAccountTransactions : ActionType
    {
        private readonly IAccountService _accountService;
        private readonly IReportServiceClient _reportServiceClient;

        [ImportingConstructor]
        public PrintAccountTransactions(IAccountService accountService, IReportServiceClient reportServiceClient)
        {
            _accountService = accountService;
            _reportServiceClient = reportServiceClient;
        }

        public override void Process(ActionData actionData)
        {
            Account account = null;
            var accountId = actionData.GetAsInteger("AccountId");
            if (accountId > 0)
            {
                account = _accountService.GetAccountById(accountId);
            }

            if (account == null)
            {
                var accountName = actionData.GetAsString("AccountName");
                if (!string.IsNullOrEmpty(accountName))
                {
                    account = _accountService.GetAccountByName(accountName);
                }
            }

            if (account != null)
            {
                _reportServiceClient.PrintAccountTransactions(account, actionData.GetAsString("AccountTransactionsFilter"));
            }
        }

        protected override object GetDefaultData()
        {
            return new { AccountId = "", AccountName = "", AccountTransactionsFilter = "" };
        }

        protected override string GetActionName()
        {
            return Resources.PrintAccountTransactions;
        }

        protected override string GetActionKey()
        {
            return "PrintAccountTransactions";
        }
    }
}
