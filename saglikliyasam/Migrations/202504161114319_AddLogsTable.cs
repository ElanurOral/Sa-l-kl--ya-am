namespace saglikliyasam.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddLogsTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UserLogs", "UserId", "dbo.kayitModels");
            DropIndex("dbo.UserLogs", new[] { "UserId" });
            CreateTable(
                "dbo.Logs",
                c => new
                    {
                        LogId = c.Int(nullable: false, identity: true),
                        UserName = c.String(nullable: false),
                        EventType = c.String(nullable: false),
                        EventTime = c.DateTime(nullable: false),
                        UserIP = c.String(),
                    })
                .PrimaryKey(t => t.LogId);
            
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.UserLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Email = c.String(nullable: false),
                        Telefon = c.String(),
                        IPAddress = c.String(),
                        LogTime = c.DateTime(nullable: false),
                        LogType = c.String(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            DropTable("dbo.Logs");
            CreateIndex("dbo.UserLogs", "UserId");
            AddForeignKey("dbo.UserLogs", "UserId", "dbo.kayitModels", "Id", cascadeDelete: true);
        }
    }
}
