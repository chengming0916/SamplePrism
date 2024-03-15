namespace SamplePrism.Persistance.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class L1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Account",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AccountTypeId = c.Int(nullable: false),
                        ForeignCurrencyId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AccountScreen",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Filter = c.Int(nullable: false),
                        DisplayAsTree = c.Boolean(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        AutomationCommandMapData = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AccountScreenValue",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AccountScreenId = c.Int(nullable: false),
                        AccountTypeId = c.Int(nullable: false),
                        AccountTypeName = c.String(unicode: false),
                        DisplayDetails = c.Boolean(nullable: false),
                        HideZeroBalanceAccounts = c.Boolean(nullable: false),
                        SortOrder = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Id, t.AccountScreenId })
                .ForeignKey("dbo.AccountScreen", t => t.AccountScreenId)
                .Index(t => t.AccountScreenId);
            
            CreateTable(
                "dbo.AccountTransactionDocument",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date = c.DateTime(nullable: false, precision: 0),
                        DocumentTypeId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AccountTransaction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AccountTransactionDocumentId = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 16, scale: 2),
                        ExchangeRate = c.Decimal(nullable: false, precision: 16, scale: 2),
                        AccountTransactionTypeId = c.Int(nullable: false),
                        SourceAccountTypeId = c.Int(nullable: false),
                        TargetAccountTypeId = c.Int(nullable: false),
                        IsReversed = c.Boolean(nullable: false),
                        Reversable = c.Boolean(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => new { t.Id, t.AccountTransactionDocumentId })
                .ForeignKey("dbo.AccountTransactionDocument", t => t.AccountTransactionDocumentId)
                .Index(t => t.AccountTransactionDocumentId);
            
            CreateTable(
                "dbo.AccountTransactionValue",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AccountTransactionId = c.Int(nullable: false),
                        AccountTransactionDocumentId = c.Int(nullable: false),
                        AccountTypeId = c.Int(nullable: false),
                        AccountId = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false, precision: 0),
                        Debit = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Credit = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Exchange = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => new { t.Id, t.AccountTransactionId, t.AccountTransactionDocumentId })
                .ForeignKey("dbo.AccountTransaction", t => new { t.AccountTransactionId, t.AccountTransactionDocumentId })
                .Index(t => new { t.AccountTransactionId, t.AccountTransactionDocumentId });
            
            CreateTable(
                "dbo.AccountTransactionDocumentTypeMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AccountTransactionDocumentTypeId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AccountTransactionDocumentType", t => t.AccountTransactionDocumentTypeId)
                .Index(t => t.AccountTransactionDocumentTypeId);
            
            CreateTable(
                "dbo.AccountTransactionDocumentType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ButtonHeader = c.String(unicode: false),
                        ButtonColor = c.String(unicode: false),
                        MasterAccountTypeId = c.Int(nullable: false),
                        DefaultAmount = c.String(unicode: false),
                        DescriptionTemplate = c.String(unicode: false),
                        ExchangeTemplate = c.String(unicode: false),
                        BatchCreateDocuments = c.Boolean(nullable: false),
                        Filter = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        PrinterTemplateId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AccountTransactionDocumentAccountMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AccountTransactionDocumentTypeId = c.Int(nullable: false),
                        AccountId = c.Int(nullable: false),
                        AccountName = c.String(unicode: false),
                        MappedAccountId = c.Int(nullable: false),
                        MappedAccountName = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AccountTransactionDocumentType", t => t.AccountTransactionDocumentTypeId)
                .Index(t => t.AccountTransactionDocumentTypeId);
            
            CreateTable(
                "dbo.AccountTransactionType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        SourceAccountTypeId = c.Int(nullable: false),
                        TargetAccountTypeId = c.Int(nullable: false),
                        DefaultSourceAccountId = c.Int(nullable: false),
                        DefaultTargetAccountId = c.Int(nullable: false),
                        ForeignCurrencyId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AccountType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DefaultFilterType = c.Int(nullable: false),
                        WorkingRule = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Tags = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ActionContainer",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AppActionId = c.Int(nullable: false),
                        AppRuleId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        ParameterValues = c.String(unicode: false),
                        CustomConstraint = c.String(unicode: false),
                        SortOrder = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AppRule", t => t.AppRuleId)
                .Index(t => t.AppRuleId);
            
            CreateTable(
                "dbo.AutomationCommandMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AutomationCommandId = c.Int(nullable: false),
                        DisplayOnTicket = c.Boolean(nullable: false),
                        DisplayOnPayment = c.Boolean(nullable: false),
                        DisplayOnOrders = c.Boolean(nullable: false),
                        DisplayOnTicketList = c.Boolean(nullable: false),
                        DisplayUnderTicket = c.Boolean(nullable: false),
                        DisplayUnderTicket2 = c.Boolean(nullable: false),
                        DisplayOnCommandSelector = c.Boolean(nullable: false),
                        EnabledStates = c.String(unicode: false),
                        VisibleStates = c.String(unicode: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AutomationCommand", t => t.AutomationCommandId)
                .Index(t => t.AutomationCommandId);
            
            CreateTable(
                "dbo.AutomationCommand",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ButtonHeader = c.String(unicode: false),
                        Color = c.String(unicode: false),
                        FontSize = c.Int(nullable: false),
                        Values = c.String(unicode: false),
                        ToggleValues = c.Boolean(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Calculation",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        Order = c.Int(nullable: false),
                        CalculationTypeId = c.Int(nullable: false),
                        AccountTransactionTypeId = c.Int(nullable: false),
                        CalculationType = c.Int(nullable: false),
                        IncludeTax = c.Boolean(nullable: false),
                        DecreaseAmount = c.Boolean(nullable: false),
                        UsePlainSum = c.Boolean(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 16, scale: 2),
                        CalculationAmount = c.Decimal(nullable: false, precision: 16, scale: 2),
                    })
                .PrimaryKey(t => new { t.Id, t.TicketId })
                .ForeignKey("dbo.Ticket", t => t.TicketId)
                .Index(t => t.TicketId);
            
            CreateTable(
                "dbo.CalculationSelector",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ButtonHeader = c.String(unicode: false),
                        ButtonColor = c.String(unicode: false),
                        FontSize = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CalculationSelectorMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CalculationSelectorId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CalculationSelector", t => t.CalculationSelectorId)
                .Index(t => t.CalculationSelectorId);
            
            CreateTable(
                "dbo.CalculationType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        CalculationMethod = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 16, scale: 2),
                        MaxAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IncludeTax = c.Boolean(nullable: false),
                        DecreaseAmount = c.Boolean(nullable: false),
                        UsePlainSum = c.Boolean(nullable: false),
                        ToggleCalculation = c.Boolean(nullable: false),
                        Name = c.String(unicode: false),
                        AccountTransactionType_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AccountTransactionType", t => t.AccountTransactionType_Id)
                .Index(t => t.AccountTransactionType_Id);
            
            CreateTable(
                "dbo.ChangePayment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketId = c.Int(nullable: false),
                        ChangePaymentTypeId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        Date = c.DateTime(nullable: false, precision: 0),
                        AccountTransactionId = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UserId = c.Int(nullable: false),
                        AccountTransaction_Id = c.Int(),
                        AccountTransaction_AccountTransactionDocumentId = c.Int(),
                    })
                .PrimaryKey(t => new { t.Id, t.TicketId })
                .ForeignKey("dbo.AccountTransaction", t => new { t.AccountTransaction_Id, t.AccountTransaction_AccountTransactionDocumentId })
                .ForeignKey("dbo.Ticket", t => t.TicketId)
                .Index(t => t.TicketId)
                .Index(t => new { t.AccountTransaction_Id, t.AccountTransaction_AccountTransactionDocumentId });
            
            CreateTable(
                "dbo.ChangePaymentTypeMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ChangePaymentTypeId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ChangePaymentType", t => t.ChangePaymentTypeId)
                .Index(t => t.ChangePaymentTypeId);
            
            CreateTable(
                "dbo.ChangePaymentType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        Account_Id = c.Int(),
                        AccountTransactionType_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Account", t => t.Account_Id)
                .ForeignKey("dbo.AccountTransactionType", t => t.AccountTransactionType_Id)
                .Index(t => t.Account_Id)
                .Index(t => t.AccountTransactionType_Id);
            
            CreateTable(
                "dbo.CostItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WarehouseConsumptionId = c.Int(nullable: false),
                        PeriodicConsumptionId = c.Int(nullable: false),
                        MenuItemId = c.Int(nullable: false),
                        PortionId = c.Int(nullable: false),
                        PortionName = c.String(unicode: false),
                        Quantity = c.Decimal(nullable: false, precision: 16, scale: 3),
                        CostPrediction = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Cost = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => new { t.Id, t.WarehouseConsumptionId, t.PeriodicConsumptionId })
                .ForeignKey("dbo.WarehouseConsumption", t => new { t.PeriodicConsumptionId, t.WarehouseConsumptionId })
                .Index(t => new { t.PeriodicConsumptionId, t.WarehouseConsumptionId });
            
            CreateTable(
                "dbo.Department",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        PriceTag = c.String(maxLength: 10, storeType: "nvarchar"),
                        WarehouseId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                        ScreenMenuId = c.Int(nullable: false),
                        TicketCreationMethod = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Entity",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EntityTypeId = c.Int(nullable: false),
                        LastUpdateTime = c.DateTime(nullable: false, precision: 0),
                        SearchString = c.String(unicode: false),
                        CustomData = c.String(unicode: false),
                        AccountId = c.Int(nullable: false),
                        WarehouseId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.EntityCustomField",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FieldType = c.Int(nullable: false),
                        EditingFormat = c.String(unicode: false),
                        ValueSource = c.String(unicode: false),
                        Hidden = c.Boolean(nullable: false),
                        Name = c.String(unicode: false),
                        EntityType_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EntityType", t => t.EntityType_Id)
                .Index(t => t.EntityType_Id);
            
            CreateTable(
                "dbo.EntityScreenItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EntityScreenId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        EntityId = c.Int(nullable: false),
                        EntityState = c.String(unicode: false),
                        SortOrder = c.Int(nullable: false),
                        LastUpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => new { t.Id, t.EntityScreenId })
                .ForeignKey("dbo.EntityScreen", t => t.EntityScreenId)
                .Index(t => t.EntityScreenId);
            
            CreateTable(
                "dbo.EntityScreen",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketTypeId = c.Int(nullable: false),
                        EntityTypeId = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        DisplayMode = c.Int(nullable: false),
                        BackgroundColor = c.String(unicode: false),
                        BackgroundImage = c.String(unicode: false),
                        FontSize = c.Int(nullable: false),
                        PageCount = c.Int(nullable: false),
                        RowCount = c.Int(nullable: false),
                        ColumnCount = c.Int(nullable: false),
                        ButtonHeight = c.Int(nullable: false),
                        DisplayState = c.String(unicode: false),
                        StateFilter = c.String(unicode: false),
                        AskTicketType = c.Boolean(nullable: false),
                        SearchValueReplacePattern = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.EntityScreenMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EntityScreenId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EntityScreen", t => t.EntityScreenId)
                .Index(t => t.EntityScreenId);
            
            CreateTable(
                "dbo.Widget",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(unicode: false),
                        EntityScreenId = c.Int(nullable: false),
                        XLocation = c.Int(nullable: false),
                        YLocation = c.Int(nullable: false),
                        Height = c.Int(nullable: false),
                        Width = c.Int(nullable: false),
                        CornerRadius = c.Int(nullable: false),
                        Angle = c.Double(nullable: false),
                        Scale = c.Double(nullable: false),
                        Properties = c.String(unicode: false),
                        CreatorName = c.String(unicode: false),
                        AutoRefresh = c.Boolean(nullable: false),
                        AutoRefreshInterval = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EntityScreen", t => t.EntityScreenId)
                .Index(t => t.EntityScreenId);
            
            CreateTable(
                "dbo.EntityStateValue",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EntityId = c.Int(nullable: false),
                        EntityStates = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.EntityType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        EntityName = c.String(unicode: false),
                        AccountTypeId = c.Int(nullable: false),
                        WarehouseTypeId = c.Int(nullable: false),
                        AccountNameTemplate = c.String(unicode: false),
                        PrimaryFieldName = c.String(unicode: false),
                        PrimaryFieldFormat = c.String(unicode: false),
                        DisplayFormat = c.String(unicode: false),
                        AccountBalanceDisplayFormat = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ForeignCurrency",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CurrencySymbol = c.String(unicode: false),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Rounding = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.InventoryItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GroupCode = c.String(unicode: false),
                        BaseUnit = c.String(unicode: false),
                        TransactionUnit = c.String(unicode: false),
                        TransactionUnitMultiplier = c.Int(nullable: false),
                        Warehouse = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.InventoryTransactionDocumentType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SourceEntityTypeId = c.Int(nullable: false),
                        TargetEntityTypeId = c.Int(nullable: false),
                        DefaultSourceEntityId = c.Int(nullable: false),
                        DefaultTargetEntityId = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        AccountTransactionType_Id = c.Int(),
                        InventoryTransactionType_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AccountTransactionType", t => t.AccountTransactionType_Id)
                .ForeignKey("dbo.InventoryTransactionType", t => t.InventoryTransactionType_Id)
                .Index(t => t.AccountTransactionType_Id)
                .Index(t => t.InventoryTransactionType_Id);
            
            CreateTable(
                "dbo.InventoryTransactionType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SourceWarehouseTypeId = c.Int(nullable: false),
                        TargetWarehouseTypeId = c.Int(nullable: false),
                        DefaultSourceWarehouseId = c.Int(nullable: false),
                        DefaultTargetWarehouseId = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.InventoryTransaction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InventoryTransactionDocumentId = c.Int(nullable: false),
                        InventoryTransactionTypeId = c.Int(nullable: false),
                        SourceWarehouseId = c.Int(nullable: false),
                        TargetWarehouseId = c.Int(nullable: false),
                        Date = c.DateTime(nullable: false, precision: 0),
                        Unit = c.String(unicode: false),
                        Multiplier = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 16, scale: 3),
                        Price = c.Decimal(nullable: false, precision: 16, scale: 2),
                        InventoryItem_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.InventoryItem", t => t.InventoryItem_Id)
                .ForeignKey("dbo.InventoryTransactionDocument", t => t.InventoryTransactionDocumentId)
                .Index(t => t.InventoryTransactionDocumentId)
                .Index(t => t.InventoryItem_Id);
            
            CreateTable(
                "dbo.InventoryTransactionDocument",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date = c.DateTime(nullable: false, precision: 0),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MenuItemPortion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(unicode: false),
                        MenuItemId = c.Int(nullable: false),
                        Multiplier = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MenuItem", t => t.MenuItemId)
                .Index(t => t.MenuItemId);
            
            CreateTable(
                "dbo.MenuItemPrice",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MenuItemPortionId = c.Int(nullable: false),
                        PriceTag = c.String(maxLength: 10, storeType: "nvarchar"),
                        Price = c.Decimal(nullable: false, precision: 16, scale: 2),
                    })
                .PrimaryKey(t => new { t.Id, t.MenuItemPortionId })
                .ForeignKey("dbo.MenuItemPortion", t => t.MenuItemPortionId)
                .Index(t => t.MenuItemPortionId);
            
            CreateTable(
                "dbo.MenuItemPriceDefinition",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PriceTag = c.String(maxLength: 10, storeType: "nvarchar"),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.MenuItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GroupCode = c.String(unicode: false),
                        Barcode = c.String(unicode: false),
                        Tag = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Numerator",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LastUpdateTime = c.Binary(),
                        Number = c.Int(nullable: false),
                        NumberFormat = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Order",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketId = c.Int(nullable: false),
                        WarehouseId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        MenuItemId = c.Int(nullable: false),
                        MenuItemName = c.String(unicode: false),
                        PortionName = c.String(unicode: false),
                        Price = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Quantity = c.Decimal(nullable: false, precision: 16, scale: 3),
                        PortionCount = c.Int(nullable: false),
                        Locked = c.Boolean(nullable: false),
                        CalculatePrice = c.Boolean(nullable: false),
                        DecreaseInventory = c.Boolean(nullable: false),
                        IncreaseInventory = c.Boolean(nullable: false),
                        OrderNumber = c.Int(nullable: false),
                        CreatingUserName = c.String(unicode: false),
                        CreatedDateTime = c.DateTime(nullable: false, precision: 0),
                        AccountTransactionTypeId = c.Int(nullable: false),
                        ProductTimerValueId = c.Int(),
                        PriceTag = c.String(unicode: false),
                        Tag = c.String(unicode: false),
                        Taxes = c.String(unicode: false),
                        OrderTags = c.String(unicode: false),
                        OrderStates = c.String(unicode: false),
                    })
                .PrimaryKey(t => new { t.Id, t.TicketId })
                .ForeignKey("dbo.ProductTimerValue", t => t.ProductTimerValueId)
                .ForeignKey("dbo.Ticket", t => t.TicketId)
                .Index(t => t.TicketId)
                .Index(t => t.ProductTimerValueId);
            
            CreateTable(
                "dbo.ProductTimerValue",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductTimerId = c.Int(nullable: false),
                        PriceType = c.Int(nullable: false),
                        PriceDuration = c.Decimal(nullable: false, precision: 16, scale: 2),
                        MinTime = c.Decimal(nullable: false, precision: 16, scale: 2),
                        TimeRounding = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Start = c.DateTime(nullable: false, precision: 0),
                        End = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.OrderTagGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        ColumnCount = c.Int(nullable: false),
                        ButtonHeight = c.Int(nullable: false),
                        FontSize = c.Int(nullable: false),
                        ButtonColor = c.String(unicode: false),
                        MaxSelectedItems = c.Int(nullable: false),
                        MinSelectedItems = c.Int(nullable: false),
                        AddTagPriceToOrderPrice = c.Boolean(nullable: false),
                        FreeTagging = c.Boolean(nullable: false),
                        SaveFreeTags = c.Boolean(nullable: false),
                        GroupTag = c.String(unicode: false),
                        TaxFree = c.Boolean(nullable: false),
                        Hidden = c.Boolean(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.OrderTagMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderTagGroupId = c.Int(nullable: false),
                        MenuItemGroupCode = c.String(unicode: false),
                        MenuItemId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.OrderTagGroup", t => t.OrderTagGroupId)
                .Index(t => t.OrderTagGroupId);
            
            CreateTable(
                "dbo.OrderTag",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(unicode: false),
                        SortOrder = c.Int(nullable: false),
                        OrderTagGroupId = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 16, scale: 2),
                        MenuItemId = c.Int(nullable: false),
                        MaxQuantity = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.OrderTagGroup", t => t.OrderTagGroupId)
                .Index(t => t.OrderTagGroupId);
            
            CreateTable(
                "dbo.PaidItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketId = c.Int(nullable: false),
                        Key = c.String(unicode: false),
                        Quantity = c.Decimal(nullable: false, precision: 16, scale: 3),
                    })
                .PrimaryKey(t => new { t.Id, t.TicketId })
                .ForeignKey("dbo.Ticket", t => t.TicketId)
                .Index(t => t.TicketId);
            
            CreateTable(
                "dbo.Payment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketId = c.Int(nullable: false),
                        PaymentTypeId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        Date = c.DateTime(nullable: false, precision: 0),
                        AccountTransactionId = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 16, scale: 2),
                        UserId = c.Int(nullable: false),
                        AccountTransaction_Id = c.Int(),
                        AccountTransaction_AccountTransactionDocumentId = c.Int(),
                    })
                .PrimaryKey(t => new { t.Id, t.TicketId })
                .ForeignKey("dbo.AccountTransaction", t => new { t.AccountTransaction_Id, t.AccountTransaction_AccountTransactionDocumentId })
                .ForeignKey("dbo.Ticket", t => t.TicketId)
                .Index(t => t.TicketId)
                .Index(t => new { t.AccountTransaction_Id, t.AccountTransaction_AccountTransactionDocumentId });
            
            CreateTable(
                "dbo.PaymentTypeMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PaymentTypeId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PaymentType", t => t.PaymentTypeId)
                .Index(t => t.PaymentTypeId);
            
            CreateTable(
                "dbo.PaymentType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        ButtonColor = c.String(unicode: false),
                        FontSize = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        Account_Id = c.Int(),
                        AccountTransactionType_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Account", t => t.Account_Id)
                .ForeignKey("dbo.AccountTransactionType", t => t.AccountTransactionType_Id)
                .Index(t => t.Account_Id)
                .Index(t => t.AccountTransactionType_Id);
            
            CreateTable(
                "dbo.PeriodicConsumptionItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WarehouseConsumptionId = c.Int(nullable: false),
                        PeriodicConsumptionId = c.Int(nullable: false),
                        InventoryItemId = c.Int(nullable: false),
                        InventoryItemName = c.String(unicode: false),
                        UnitName = c.String(unicode: false),
                        UnitMultiplier = c.Decimal(nullable: false, precision: 16, scale: 2),
                        InStock = c.Decimal(nullable: false, precision: 16, scale: 3),
                        Added = c.Decimal(nullable: false, precision: 16, scale: 3),
                        Removed = c.Decimal(nullable: false, precision: 16, scale: 3),
                        Consumption = c.Decimal(nullable: false, precision: 16, scale: 3),
                        PhysicalInventory = c.Decimal(precision: 16, scale: 3),
                        Cost = c.Decimal(nullable: false, precision: 16, scale: 2),
                    })
                .PrimaryKey(t => new { t.Id, t.WarehouseConsumptionId, t.PeriodicConsumptionId })
                .ForeignKey("dbo.WarehouseConsumption", t => new { t.PeriodicConsumptionId, t.WarehouseConsumptionId })
                .Index(t => new { t.PeriodicConsumptionId, t.WarehouseConsumptionId });
            
            CreateTable(
                "dbo.PeriodicConsumption",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WorkPeriodId = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false, precision: 0),
                        EndDate = c.DateTime(nullable: false, precision: 0),
                        LastUpdateTime = c.DateTime(nullable: false, precision: 0),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.WarehouseConsumption",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PeriodicConsumptionId = c.Int(nullable: false),
                        WarehouseId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Id, t.PeriodicConsumptionId })
                .ForeignKey("dbo.PeriodicConsumption", t => t.PeriodicConsumptionId)
                .Index(t => t.PeriodicConsumptionId);
            
            CreateTable(
                "dbo.Permission",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Value = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.UserRole", t => t.UserRoleId)
                .Index(t => t.UserRoleId);
            
            CreateTable(
                "dbo.PrinterMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PrintJobId = c.Int(nullable: false),
                        MenuItemGroupCode = c.String(unicode: false),
                        MenuItemId = c.Int(nullable: false),
                        PrinterId = c.Int(nullable: false),
                        PrinterTemplateId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PrintJob", t => t.PrintJobId)
                .Index(t => t.PrintJobId);
            
            CreateTable(
                "dbo.Printer",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ShareName = c.String(unicode: false),
                        PrinterType = c.Int(nullable: false),
                        CodePage = c.Int(nullable: false),
                        CharsPerLine = c.Int(nullable: false),
                        PageHeight = c.Int(nullable: false),
                        CustomPrinterName = c.String(unicode: false),
                        CustomPrinterData = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PrinterTemplate",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Template = c.String(unicode: false),
                        MergeLines = c.Boolean(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PrintJob",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WhatToPrint = c.Int(nullable: false),
                        UseForPaidTickets = c.Boolean(nullable: false),
                        ExcludeTax = c.Boolean(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ProductTimer",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PriceType = c.Int(nullable: false),
                        PriceDuration = c.Decimal(nullable: false, precision: 16, scale: 2),
                        MinTime = c.Decimal(nullable: false, precision: 16, scale: 2),
                        TimeRounding = c.Decimal(nullable: false, precision: 16, scale: 2),
                        StartTime = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ProdcutTimerMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductTimerId = c.Int(nullable: false),
                        MenuItemGroupCode = c.String(unicode: false),
                        MenuItemId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ProductTimer", t => t.ProductTimerId)
                .Index(t => t.ProductTimerId);
            
            CreateTable(
                "dbo.ProgramSettingValue",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Value = c.String(maxLength: 250, storeType: "nvarchar"),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.RecipeItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RecipeId = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 16, scale: 3),
                        InventoryItem_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.InventoryItem", t => t.InventoryItem_Id)
                .ForeignKey("dbo.Recipe", t => t.RecipeId)
                .Index(t => t.RecipeId)
                .Index(t => t.InventoryItem_Id);
            
            CreateTable(
                "dbo.Recipe",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FixedCost = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Name = c.String(unicode: false),
                        Portion_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MenuItemPortion", t => t.Portion_Id)
                .Index(t => t.Portion_Id);
            
            CreateTable(
                "dbo.AppAction",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ActionType = c.String(unicode: false),
                        Parameter = c.String(unicode: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AppRule",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EventName = c.String(unicode: false),
                        EventConstraints = c.String(unicode: false),
                        CustomConstraint = c.String(unicode: false),
                        RuleConstraints = c.String(unicode: false),
                        ConstraintMatch = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AppRuleMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AppRuleId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AppRule", t => t.AppRuleId)
                .Index(t => t.AppRuleId);
            
            CreateTable(
                "dbo.ScreenMenuCategory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(unicode: false),
                        SortOrder = c.Int(nullable: false),
                        ScreenMenuId = c.Int(nullable: false),
                        MostUsedItemsCategory = c.Boolean(nullable: false),
                        ColumnCount = c.Int(nullable: false),
                        MenuItemButtonHeight = c.Int(nullable: false),
                        MenuItemButtonColor = c.String(unicode: false),
                        MenuItemFontSize = c.Double(nullable: false),
                        WrapText = c.Boolean(nullable: false),
                        PageCount = c.Int(nullable: false),
                        MainButtonHeight = c.Int(nullable: false),
                        MainButtonColor = c.String(unicode: false),
                        MainFontSize = c.Double(nullable: false),
                        SubButtonHeight = c.Int(nullable: false),
                        SubButtonRows = c.Int(nullable: false),
                        SubButtonColorDef = c.String(unicode: false),
                        NumeratorType = c.Int(nullable: false),
                        NumeratorValues = c.String(unicode: false),
                        AlphaButtonValues = c.String(unicode: false),
                        ImagePath = c.String(unicode: false),
                        MaxItems = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ScreenMenu", t => t.ScreenMenuId)
                .Index(t => t.ScreenMenuId);
            
            CreateTable(
                "dbo.ScreenMenuItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(unicode: false),
                        ScreenMenuCategoryId = c.Int(nullable: false),
                        MenuItemId = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        AutoSelect = c.Boolean(nullable: false),
                        ButtonColor = c.String(unicode: false),
                        Quantity = c.Int(nullable: false),
                        ImagePath = c.String(unicode: false),
                        FontSize = c.Double(nullable: false),
                        SubMenuTag = c.String(unicode: false),
                        ItemPortion = c.String(unicode: false),
                        OrderTags = c.String(unicode: false),
                        OrderStates = c.String(unicode: false),
                        AutomationCommand = c.String(unicode: false),
                        AutomationCommandValue = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ScreenMenuCategory", t => t.ScreenMenuCategoryId)
                .Index(t => t.ScreenMenuCategoryId);
            
            CreateTable(
                "dbo.ScreenMenu",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CategoryColumnCount = c.Int(nullable: false),
                        CategoryColumnWidthRate = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Script",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        HandlerName = c.String(unicode: false),
                        Code = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.State",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        GroupName = c.String(unicode: false),
                        StateType = c.Int(nullable: false),
                        Color = c.String(unicode: false),
                        ShowOnEndOfDayReport = c.Boolean(nullable: false),
                        ShowOnProductReport = c.Boolean(nullable: false),
                        ShowOnTicket = c.Boolean(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TaskToken",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TaskId = c.Int(nullable: false),
                        Caption = c.String(unicode: false),
                        Value = c.String(unicode: false),
                        Type = c.Int(nullable: false),
                        ReferenceTypeId = c.Int(nullable: false),
                        ReferenceId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Id, t.TaskId })
                .ForeignKey("dbo.Task", t => t.TaskId)
                .Index(t => t.TaskId);
            
            CreateTable(
                "dbo.Task",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TaskTypeId = c.Int(nullable: false),
                        Content = c.String(unicode: false),
                        StartDate = c.DateTime(nullable: false, precision: 0),
                        EndDate = c.DateTime(nullable: false, precision: 0),
                        CustomData = c.String(unicode: false),
                        Completed = c.Boolean(nullable: false),
                        LastUpdateTime = c.DateTime(nullable: false, precision: 0),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TaskType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TaskCustomField",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TaskTypeId = c.Int(nullable: false),
                        FieldType = c.Int(nullable: false),
                        EditingFormat = c.String(unicode: false),
                        DisplayFormat = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => new { t.Id, t.TaskTypeId })
                .ForeignKey("dbo.TaskType", t => t.TaskTypeId)
                .Index(t => t.TaskTypeId);
            
            CreateTable(
                "dbo.TaxTemplate",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        Rate = c.Decimal(nullable: false, precision: 16, scale: 2),
                        Rounding = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        AccountTransactionType_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AccountTransactionType", t => t.AccountTransactionType_Id)
                .Index(t => t.AccountTransactionType_Id);
            
            CreateTable(
                "dbo.TaxTemplateMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TaxTemplateId = c.Int(nullable: false),
                        MenuItemGroupCode = c.String(unicode: false),
                        MenuItemId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.TaxTemplate", t => t.TaxTemplateId)
                .Index(t => t.TaxTemplateId);
            
            CreateTable(
                "dbo.Terminal",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsDefault = c.Boolean(nullable: false),
                        AutoLogout = c.Boolean(nullable: false),
                        ReportPrinterId = c.Int(nullable: false),
                        TransactionPrinterId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TicketEntity",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EntityTypeId = c.Int(nullable: false),
                        EntityId = c.Int(nullable: false),
                        AccountId = c.Int(nullable: false),
                        AccountTypeId = c.Int(nullable: false),
                        EntityName = c.String(unicode: false),
                        EntityCustomData = c.String(unicode: false),
                        Ticket_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Ticket", t => t.Ticket_Id)
                .Index(t => t.Ticket_Id);
            
            CreateTable(
                "dbo.Ticket",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        LastUpdateTime = c.DateTime(nullable: false, precision: 0),
                        TicketNumber = c.String(unicode: false),
                        Date = c.DateTime(nullable: false, precision: 0),
                        LastOrderDate = c.DateTime(nullable: false, precision: 0),
                        LastPaymentDate = c.DateTime(nullable: false, precision: 0),
                        IsClosed = c.Boolean(nullable: false),
                        IsLocked = c.Boolean(nullable: false),
                        RemainingAmount = c.Decimal(nullable: false, precision: 16, scale: 2),
                        TotalAmount = c.Decimal(nullable: false, precision: 16, scale: 2),
                        DepartmentId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                        Note = c.String(unicode: false),
                        LastModifiedUserName = c.String(unicode: false),
                        TicketTags = c.String(unicode: false),
                        TicketStates = c.String(unicode: false),
                        TicketLogs = c.String(unicode: false),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxIncluded = c.Boolean(nullable: false),
                        Name = c.String(unicode: false),
                        TransactionDocument_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AccountTransactionDocument", t => t.TransactionDocument_Id)
                .Index(t => t.TransactionDocument_Id);
            
            CreateTable(
                "dbo.TicketTagGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SortOrder = c.Int(nullable: false),
                        FreeTagging = c.Boolean(nullable: false),
                        SaveFreeTags = c.Boolean(nullable: false),
                        ButtonColorWhenTagSelected = c.String(unicode: false),
                        ButtonColorWhenNoTagSelected = c.String(unicode: false),
                        ForceValue = c.Boolean(nullable: false),
                        AskBeforeCreatingTicket = c.Boolean(nullable: false),
                        DataType = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TicketTagMap",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketTagGroupId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        UserRoleId = c.Int(nullable: false),
                        TicketTypeId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.TicketTagGroup", t => t.TicketTagGroupId)
                .Index(t => t.TicketTagGroupId);
            
            CreateTable(
                "dbo.TicketTag",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketTagGroupId = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.TicketTagGroup", t => t.TicketTagGroupId)
                .Index(t => t.TicketTagGroupId);
            
            CreateTable(
                "dbo.TicketType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ScreenMenuId = c.Int(nullable: false),
                        TaxIncluded = c.Boolean(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                        OrderNumerator_Id = c.Int(),
                        SaleTransactionType_Id = c.Int(),
                        TicketNumerator_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Numerator", t => t.OrderNumerator_Id)
                .ForeignKey("dbo.AccountTransactionType", t => t.SaleTransactionType_Id)
                .ForeignKey("dbo.Numerator", t => t.TicketNumerator_Id)
                .Index(t => t.OrderNumerator_Id)
                .Index(t => t.SaleTransactionType_Id)
                .Index(t => t.TicketNumerator_Id);
            
            CreateTable(
                "dbo.EntityTypeAssignment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketTypeId = c.Int(nullable: false),
                        EntityTypeId = c.Int(nullable: false),
                        EntityTypeName = c.String(unicode: false),
                        AskBeforeCreatingTicket = c.Boolean(nullable: false),
                        State = c.String(unicode: false),
                        CopyToNewTickets = c.Boolean(nullable: false),
                        SortOrder = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Id, t.TicketTypeId })
                .ForeignKey("dbo.TicketType", t => t.TicketTypeId)
                .Index(t => t.TicketTypeId);
            
            CreateTable(
                "dbo.MenuAssignment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketTypeId = c.Int(nullable: false),
                        TerminalId = c.Int(nullable: false),
                        MenuId = c.Int(nullable: false),
                        TerminalName = c.String(unicode: false),
                        SortOrder = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Id, t.TicketTypeId })
                .ForeignKey("dbo.TicketType", t => t.TicketTypeId)
                .Index(t => t.TicketTypeId);
            
            CreateTable(
                "dbo.Trigger",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Expression = c.String(unicode: false),
                        LastTrigger = c.DateTime(nullable: false, precision: 0),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.UserRole",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsAdmin = c.Boolean(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.User",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PinCode = c.String(unicode: false),
                        Name = c.String(unicode: false),
                        UserRole_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.UserRole", t => t.UserRole_Id)
                .Index(t => t.UserRole_Id);
            
            CreateTable(
                "dbo.Warehouse",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WarehouseTypeId = c.Int(nullable: false),
                        SortOrder = c.Int(nullable: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.WarehouseType",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.WorkPeriod",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StartDate = c.DateTime(nullable: false, precision: 0),
                        EndDate = c.DateTime(nullable: false, precision: 0),
                        StartDescription = c.String(unicode: false),
                        EndDescription = c.String(unicode: false),
                        Name = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AccountTransactionDocumentTypeAccountTransactionType",
                c => new
                    {
                        AccountTransactionDocumentType_Id = c.Int(nullable: false),
                        AccountTransactionType_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.AccountTransactionDocumentType_Id, t.AccountTransactionType_Id })
                .ForeignKey("dbo.AccountTransactionDocumentType", t => t.AccountTransactionDocumentType_Id)
                .ForeignKey("dbo.AccountTransactionType", t => t.AccountTransactionType_Id)
                .Index(t => t.AccountTransactionDocumentType_Id)
                .Index(t => t.AccountTransactionType_Id);
            
            CreateTable(
                "dbo.CalculationSelectorCalculationType",
                c => new
                    {
                        CalculationSelector_Id = c.Int(nullable: false),
                        CalculationType_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.CalculationSelector_Id, t.CalculationType_Id })
                .ForeignKey("dbo.CalculationSelector", t => t.CalculationSelector_Id)
                .ForeignKey("dbo.CalculationType", t => t.CalculationType_Id)
                .Index(t => t.CalculationSelector_Id)
                .Index(t => t.CalculationType_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "UserRole_Id", "dbo.UserRole");
            DropForeignKey("dbo.Permission", "UserRoleId", "dbo.UserRole");
            DropForeignKey("dbo.TicketType", "TicketNumerator_Id", "dbo.Numerator");
            DropForeignKey("dbo.TicketType", "SaleTransactionType_Id", "dbo.AccountTransactionType");
            DropForeignKey("dbo.TicketType", "OrderNumerator_Id", "dbo.Numerator");
            DropForeignKey("dbo.MenuAssignment", "TicketTypeId", "dbo.TicketType");
            DropForeignKey("dbo.EntityTypeAssignment", "TicketTypeId", "dbo.TicketType");
            DropForeignKey("dbo.TicketTag", "TicketTagGroupId", "dbo.TicketTagGroup");
            DropForeignKey("dbo.TicketTagMap", "TicketTagGroupId", "dbo.TicketTagGroup");
            DropForeignKey("dbo.Ticket", "TransactionDocument_Id", "dbo.AccountTransactionDocument");
            DropForeignKey("dbo.TicketEntity", "Ticket_Id", "dbo.Ticket");
            DropForeignKey("dbo.Payment", "TicketId", "dbo.Ticket");
            DropForeignKey("dbo.PaidItem", "TicketId", "dbo.Ticket");
            DropForeignKey("dbo.Order", "TicketId", "dbo.Ticket");
            DropForeignKey("dbo.ChangePayment", "TicketId", "dbo.Ticket");
            DropForeignKey("dbo.Calculation", "TicketId", "dbo.Ticket");
            DropForeignKey("dbo.TaxTemplateMap", "TaxTemplateId", "dbo.TaxTemplate");
            DropForeignKey("dbo.TaxTemplate", "AccountTransactionType_Id", "dbo.AccountTransactionType");
            DropForeignKey("dbo.TaskCustomField", "TaskTypeId", "dbo.TaskType");
            DropForeignKey("dbo.TaskToken", "TaskId", "dbo.Task");
            DropForeignKey("dbo.ScreenMenuCategory", "ScreenMenuId", "dbo.ScreenMenu");
            DropForeignKey("dbo.ScreenMenuItem", "ScreenMenuCategoryId", "dbo.ScreenMenuCategory");
            DropForeignKey("dbo.AppRuleMap", "AppRuleId", "dbo.AppRule");
            DropForeignKey("dbo.ActionContainer", "AppRuleId", "dbo.AppRule");
            DropForeignKey("dbo.RecipeItem", "RecipeId", "dbo.Recipe");
            DropForeignKey("dbo.Recipe", "Portion_Id", "dbo.MenuItemPortion");
            DropForeignKey("dbo.RecipeItem", "InventoryItem_Id", "dbo.InventoryItem");
            DropForeignKey("dbo.ProdcutTimerMap", "ProductTimerId", "dbo.ProductTimer");
            DropForeignKey("dbo.PrinterMap", "PrintJobId", "dbo.PrintJob");
            DropForeignKey("dbo.WarehouseConsumption", "PeriodicConsumptionId", "dbo.PeriodicConsumption");
            DropForeignKey("dbo.PeriodicConsumptionItem", new[] { "PeriodicConsumptionId", "WarehouseConsumptionId" }, "dbo.WarehouseConsumption");
            DropForeignKey("dbo.CostItem", new[] { "PeriodicConsumptionId", "WarehouseConsumptionId" }, "dbo.WarehouseConsumption");
            DropForeignKey("dbo.PaymentTypeMap", "PaymentTypeId", "dbo.PaymentType");
            DropForeignKey("dbo.PaymentType", "AccountTransactionType_Id", "dbo.AccountTransactionType");
            DropForeignKey("dbo.PaymentType", "Account_Id", "dbo.Account");
            DropForeignKey("dbo.Payment", new[] { "AccountTransaction_Id", "AccountTransaction_AccountTransactionDocumentId" }, "dbo.AccountTransaction");
            DropForeignKey("dbo.OrderTag", "OrderTagGroupId", "dbo.OrderTagGroup");
            DropForeignKey("dbo.OrderTagMap", "OrderTagGroupId", "dbo.OrderTagGroup");
            DropForeignKey("dbo.Order", "ProductTimerValueId", "dbo.ProductTimerValue");
            DropForeignKey("dbo.MenuItemPortion", "MenuItemId", "dbo.MenuItem");
            DropForeignKey("dbo.MenuItemPrice", "MenuItemPortionId", "dbo.MenuItemPortion");
            DropForeignKey("dbo.InventoryTransaction", "InventoryTransactionDocumentId", "dbo.InventoryTransactionDocument");
            DropForeignKey("dbo.InventoryTransaction", "InventoryItem_Id", "dbo.InventoryItem");
            DropForeignKey("dbo.InventoryTransactionDocumentType", "InventoryTransactionType_Id", "dbo.InventoryTransactionType");
            DropForeignKey("dbo.InventoryTransactionDocumentType", "AccountTransactionType_Id", "dbo.AccountTransactionType");
            DropForeignKey("dbo.EntityCustomField", "EntityType_Id", "dbo.EntityType");
            DropForeignKey("dbo.Widget", "EntityScreenId", "dbo.EntityScreen");
            DropForeignKey("dbo.EntityScreenItem", "EntityScreenId", "dbo.EntityScreen");
            DropForeignKey("dbo.EntityScreenMap", "EntityScreenId", "dbo.EntityScreen");
            DropForeignKey("dbo.ChangePaymentTypeMap", "ChangePaymentTypeId", "dbo.ChangePaymentType");
            DropForeignKey("dbo.ChangePaymentType", "AccountTransactionType_Id", "dbo.AccountTransactionType");
            DropForeignKey("dbo.ChangePaymentType", "Account_Id", "dbo.Account");
            DropForeignKey("dbo.ChangePayment", new[] { "AccountTransaction_Id", "AccountTransaction_AccountTransactionDocumentId" }, "dbo.AccountTransaction");
            DropForeignKey("dbo.CalculationSelectorCalculationType", "CalculationType_Id", "dbo.CalculationType");
            DropForeignKey("dbo.CalculationSelectorCalculationType", "CalculationSelector_Id", "dbo.CalculationSelector");
            DropForeignKey("dbo.CalculationType", "AccountTransactionType_Id", "dbo.AccountTransactionType");
            DropForeignKey("dbo.CalculationSelectorMap", "CalculationSelectorId", "dbo.CalculationSelector");
            DropForeignKey("dbo.AutomationCommandMap", "AutomationCommandId", "dbo.AutomationCommand");
            DropForeignKey("dbo.AccountTransactionDocumentTypeAccountTransactionType", "AccountTransactionType_Id", "dbo.AccountTransactionType");
            DropForeignKey("dbo.AccountTransactionDocumentTypeAccountTransactionType", "AccountTransactionDocumentType_Id", "dbo.AccountTransactionDocumentType");
            DropForeignKey("dbo.AccountTransactionDocumentTypeMap", "AccountTransactionDocumentTypeId", "dbo.AccountTransactionDocumentType");
            DropForeignKey("dbo.AccountTransactionDocumentAccountMap", "AccountTransactionDocumentTypeId", "dbo.AccountTransactionDocumentType");
            DropForeignKey("dbo.AccountTransaction", "AccountTransactionDocumentId", "dbo.AccountTransactionDocument");
            DropForeignKey("dbo.AccountTransactionValue", new[] { "AccountTransactionId", "AccountTransactionDocumentId" }, "dbo.AccountTransaction");
            DropForeignKey("dbo.AccountScreenValue", "AccountScreenId", "dbo.AccountScreen");
            DropIndex("dbo.CalculationSelectorCalculationType", new[] { "CalculationType_Id" });
            DropIndex("dbo.CalculationSelectorCalculationType", new[] { "CalculationSelector_Id" });
            DropIndex("dbo.AccountTransactionDocumentTypeAccountTransactionType", new[] { "AccountTransactionType_Id" });
            DropIndex("dbo.AccountTransactionDocumentTypeAccountTransactionType", new[] { "AccountTransactionDocumentType_Id" });
            DropIndex("dbo.User", new[] { "UserRole_Id" });
            DropIndex("dbo.MenuAssignment", new[] { "TicketTypeId" });
            DropIndex("dbo.EntityTypeAssignment", new[] { "TicketTypeId" });
            DropIndex("dbo.TicketType", new[] { "TicketNumerator_Id" });
            DropIndex("dbo.TicketType", new[] { "SaleTransactionType_Id" });
            DropIndex("dbo.TicketType", new[] { "OrderNumerator_Id" });
            DropIndex("dbo.TicketTag", new[] { "TicketTagGroupId" });
            DropIndex("dbo.TicketTagMap", new[] { "TicketTagGroupId" });
            DropIndex("dbo.Ticket", new[] { "TransactionDocument_Id" });
            DropIndex("dbo.TicketEntity", new[] { "Ticket_Id" });
            DropIndex("dbo.TaxTemplateMap", new[] { "TaxTemplateId" });
            DropIndex("dbo.TaxTemplate", new[] { "AccountTransactionType_Id" });
            DropIndex("dbo.TaskCustomField", new[] { "TaskTypeId" });
            DropIndex("dbo.TaskToken", new[] { "TaskId" });
            DropIndex("dbo.ScreenMenuItem", new[] { "ScreenMenuCategoryId" });
            DropIndex("dbo.ScreenMenuCategory", new[] { "ScreenMenuId" });
            DropIndex("dbo.AppRuleMap", new[] { "AppRuleId" });
            DropIndex("dbo.Recipe", new[] { "Portion_Id" });
            DropIndex("dbo.RecipeItem", new[] { "InventoryItem_Id" });
            DropIndex("dbo.RecipeItem", new[] { "RecipeId" });
            DropIndex("dbo.ProdcutTimerMap", new[] { "ProductTimerId" });
            DropIndex("dbo.PrinterMap", new[] { "PrintJobId" });
            DropIndex("dbo.Permission", new[] { "UserRoleId" });
            DropIndex("dbo.WarehouseConsumption", new[] { "PeriodicConsumptionId" });
            DropIndex("dbo.PeriodicConsumptionItem", new[] { "PeriodicConsumptionId", "WarehouseConsumptionId" });
            DropIndex("dbo.PaymentType", new[] { "AccountTransactionType_Id" });
            DropIndex("dbo.PaymentType", new[] { "Account_Id" });
            DropIndex("dbo.PaymentTypeMap", new[] { "PaymentTypeId" });
            DropIndex("dbo.Payment", new[] { "AccountTransaction_Id", "AccountTransaction_AccountTransactionDocumentId" });
            DropIndex("dbo.Payment", new[] { "TicketId" });
            DropIndex("dbo.PaidItem", new[] { "TicketId" });
            DropIndex("dbo.OrderTag", new[] { "OrderTagGroupId" });
            DropIndex("dbo.OrderTagMap", new[] { "OrderTagGroupId" });
            DropIndex("dbo.Order", new[] { "ProductTimerValueId" });
            DropIndex("dbo.Order", new[] { "TicketId" });
            DropIndex("dbo.MenuItemPrice", new[] { "MenuItemPortionId" });
            DropIndex("dbo.MenuItemPortion", new[] { "MenuItemId" });
            DropIndex("dbo.InventoryTransaction", new[] { "InventoryItem_Id" });
            DropIndex("dbo.InventoryTransaction", new[] { "InventoryTransactionDocumentId" });
            DropIndex("dbo.InventoryTransactionDocumentType", new[] { "InventoryTransactionType_Id" });
            DropIndex("dbo.InventoryTransactionDocumentType", new[] { "AccountTransactionType_Id" });
            DropIndex("dbo.Widget", new[] { "EntityScreenId" });
            DropIndex("dbo.EntityScreenMap", new[] { "EntityScreenId" });
            DropIndex("dbo.EntityScreenItem", new[] { "EntityScreenId" });
            DropIndex("dbo.EntityCustomField", new[] { "EntityType_Id" });
            DropIndex("dbo.CostItem", new[] { "PeriodicConsumptionId", "WarehouseConsumptionId" });
            DropIndex("dbo.ChangePaymentType", new[] { "AccountTransactionType_Id" });
            DropIndex("dbo.ChangePaymentType", new[] { "Account_Id" });
            DropIndex("dbo.ChangePaymentTypeMap", new[] { "ChangePaymentTypeId" });
            DropIndex("dbo.ChangePayment", new[] { "AccountTransaction_Id", "AccountTransaction_AccountTransactionDocumentId" });
            DropIndex("dbo.ChangePayment", new[] { "TicketId" });
            DropIndex("dbo.CalculationType", new[] { "AccountTransactionType_Id" });
            DropIndex("dbo.CalculationSelectorMap", new[] { "CalculationSelectorId" });
            DropIndex("dbo.Calculation", new[] { "TicketId" });
            DropIndex("dbo.AutomationCommandMap", new[] { "AutomationCommandId" });
            DropIndex("dbo.ActionContainer", new[] { "AppRuleId" });
            DropIndex("dbo.AccountTransactionDocumentAccountMap", new[] { "AccountTransactionDocumentTypeId" });
            DropIndex("dbo.AccountTransactionDocumentTypeMap", new[] { "AccountTransactionDocumentTypeId" });
            DropIndex("dbo.AccountTransactionValue", new[] { "AccountTransactionId", "AccountTransactionDocumentId" });
            DropIndex("dbo.AccountTransaction", new[] { "AccountTransactionDocumentId" });
            DropIndex("dbo.AccountScreenValue", new[] { "AccountScreenId" });
            DropTable("dbo.CalculationSelectorCalculationType");
            DropTable("dbo.AccountTransactionDocumentTypeAccountTransactionType");
            DropTable("dbo.WorkPeriod");
            DropTable("dbo.WarehouseType");
            DropTable("dbo.Warehouse");
            DropTable("dbo.User");
            DropTable("dbo.UserRole");
            DropTable("dbo.Trigger");
            DropTable("dbo.MenuAssignment");
            DropTable("dbo.EntityTypeAssignment");
            DropTable("dbo.TicketType");
            DropTable("dbo.TicketTag");
            DropTable("dbo.TicketTagMap");
            DropTable("dbo.TicketTagGroup");
            DropTable("dbo.Ticket");
            DropTable("dbo.TicketEntity");
            DropTable("dbo.Terminal");
            DropTable("dbo.TaxTemplateMap");
            DropTable("dbo.TaxTemplate");
            DropTable("dbo.TaskCustomField");
            DropTable("dbo.TaskType");
            DropTable("dbo.Task");
            DropTable("dbo.TaskToken");
            DropTable("dbo.State");
            DropTable("dbo.Script");
            DropTable("dbo.ScreenMenu");
            DropTable("dbo.ScreenMenuItem");
            DropTable("dbo.ScreenMenuCategory");
            DropTable("dbo.AppRuleMap");
            DropTable("dbo.AppRule");
            DropTable("dbo.AppAction");
            DropTable("dbo.Recipe");
            DropTable("dbo.RecipeItem");
            DropTable("dbo.ProgramSettingValue");
            DropTable("dbo.ProdcutTimerMap");
            DropTable("dbo.ProductTimer");
            DropTable("dbo.PrintJob");
            DropTable("dbo.PrinterTemplate");
            DropTable("dbo.Printer");
            DropTable("dbo.PrinterMap");
            DropTable("dbo.Permission");
            DropTable("dbo.WarehouseConsumption");
            DropTable("dbo.PeriodicConsumption");
            DropTable("dbo.PeriodicConsumptionItem");
            DropTable("dbo.PaymentType");
            DropTable("dbo.PaymentTypeMap");
            DropTable("dbo.Payment");
            DropTable("dbo.PaidItem");
            DropTable("dbo.OrderTag");
            DropTable("dbo.OrderTagMap");
            DropTable("dbo.OrderTagGroup");
            DropTable("dbo.ProductTimerValue");
            DropTable("dbo.Order");
            DropTable("dbo.Numerator");
            DropTable("dbo.MenuItem");
            DropTable("dbo.MenuItemPriceDefinition");
            DropTable("dbo.MenuItemPrice");
            DropTable("dbo.MenuItemPortion");
            DropTable("dbo.InventoryTransactionDocument");
            DropTable("dbo.InventoryTransaction");
            DropTable("dbo.InventoryTransactionType");
            DropTable("dbo.InventoryTransactionDocumentType");
            DropTable("dbo.InventoryItem");
            DropTable("dbo.ForeignCurrency");
            DropTable("dbo.EntityType");
            DropTable("dbo.EntityStateValue");
            DropTable("dbo.Widget");
            DropTable("dbo.EntityScreenMap");
            DropTable("dbo.EntityScreen");
            DropTable("dbo.EntityScreenItem");
            DropTable("dbo.EntityCustomField");
            DropTable("dbo.Entity");
            DropTable("dbo.Department");
            DropTable("dbo.CostItem");
            DropTable("dbo.ChangePaymentType");
            DropTable("dbo.ChangePaymentTypeMap");
            DropTable("dbo.ChangePayment");
            DropTable("dbo.CalculationType");
            DropTable("dbo.CalculationSelectorMap");
            DropTable("dbo.CalculationSelector");
            DropTable("dbo.Calculation");
            DropTable("dbo.AutomationCommand");
            DropTable("dbo.AutomationCommandMap");
            DropTable("dbo.ActionContainer");
            DropTable("dbo.AccountType");
            DropTable("dbo.AccountTransactionType");
            DropTable("dbo.AccountTransactionDocumentAccountMap");
            DropTable("dbo.AccountTransactionDocumentType");
            DropTable("dbo.AccountTransactionDocumentTypeMap");
            DropTable("dbo.AccountTransactionValue");
            DropTable("dbo.AccountTransaction");
            DropTable("dbo.AccountTransactionDocument");
            DropTable("dbo.AccountScreenValue");
            DropTable("dbo.AccountScreen");
            DropTable("dbo.Account");
        }
    }
}
