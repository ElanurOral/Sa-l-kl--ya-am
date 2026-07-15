namespace saglikliyasam.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddActiveSessionTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ActiveSessions",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    UserId = c.Int(nullable: false),
                    SessionId = c.String(nullable: false, maxLength: 50),
                    LastActive = c.DateTime(nullable: false),
                    NewLoginAttempt = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.Id);
        }

        public override void Down()
        {
            DropTable("dbo.ActiveSessions");
        }
    }
}
