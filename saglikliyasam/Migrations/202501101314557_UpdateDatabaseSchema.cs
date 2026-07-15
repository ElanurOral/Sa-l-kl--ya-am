namespace saglikliyasam.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabaseSchema : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.KayitModels", "Rol", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.KayitModels", "Rol", c => c.String(nullable: false));
        }
    }
}
