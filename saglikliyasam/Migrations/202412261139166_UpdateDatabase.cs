namespace saglikliyasam.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabase : DbMigration
    {
        public override void Up()
        {
            // Yeni tabloyu oluştur
            CreateTable(
                "dbo.KayitModels",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Isim = c.String(nullable: false),
                    Soyisim = c.String(nullable: false),
                    Telefon = c.String(nullable: false),
                    Email = c.String(nullable: false),
                    KullaniciAdi = c.String(nullable: false),
                    Sifre = c.String(nullable: false),
                    Rol = c.String(nullable: false, defaultValue: "User") // Default olarak 'User' atanabilir
                })
                .PrimaryKey(t => t.Id);

            // Eski tablodan verileri taşı
            Sql(@"
        INSERT INTO dbo.KayitModels (Id, Isim, Soyisim, Telefon, Email, KullaniciAdi, Sifre, Rol)
        SELECT id, isim, soyisim, phone, email, uname, password, 'User'
        FROM dbo.kayits
    ");

            // Eski tabloyu kaldır
            DropTable("dbo.kayits");
        }

        public override void Down()
        {
            // Eski tabloyu yeniden oluştur
            CreateTable(
                "dbo.kayits",
                c => new
                {
                    id = c.Int(nullable: false, identity: true),
                    isim = c.String(),
                    soyisim = c.String(),
                    email = c.String(),
                    phone = c.String(),
                    date = c.String(),
                    gender = c.String(),
                    size = c.String(),
                    kilo = c.String(),
                    uname = c.String(),
                    password = c.String(),
                    rol = c.String() // Eski tabloya 'Rol' sütunu ekleniyor
                })
                .PrimaryKey(t => t.id);

            // Verileri yeni tablodan eski tabloya taşı
            Sql(@"
        INSERT INTO dbo.kayits (id, isim, soyisim, phone, email, uname, password, rol)
        SELECT Id, Isim, Soyisim, Telefon, Email, KullaniciAdi, Sifre, Rol
        FROM dbo.KayitModels
    ");

            // Yeni tabloyu kaldır
            DropTable("dbo.KayitModels");
        }
    }
}
