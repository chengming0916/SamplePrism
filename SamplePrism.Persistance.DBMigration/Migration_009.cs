using System.Data.Entity;
using System.Linq;
using FluentMigrator;
using SamplePrism.Domain.Models.Settings;
using SamplePrism.Localization.Properties;
using SamplePrism.Presentation.Services.Common;

namespace SamplePrism.Persistance.DBMigration
{
    [Migration(9)]
    public class Migration_009 : Migration
    {
        public override void Up()
        {
            Create.Column("PrimaryFieldName").OnTable("EntityTypes").AsString(128).Nullable();
            Create.Column("PrimaryFieldFormat").OnTable("EntityTypes").AsString(128).Nullable();
        }

        public override void Down()
        {

        }
    }
}