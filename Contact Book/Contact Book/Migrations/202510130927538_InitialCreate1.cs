namespace Contact_Book.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Persons", "Name", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Persons", "Surname", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Persons", "Email", c => c.String(nullable: false));
            AlterColumn("dbo.Persons", "Phone", c => c.String(nullable: false));
            AlterColumn("dbo.Persons", "TrIDNumber", c => c.String(nullable: false, maxLength: 11));
            AlterColumn("dbo.Persons", "dateBirth", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Persons", "UserName", c => c.String(nullable: false));
            AlterColumn("dbo.Persons", "Password", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Persons", "Password", c => c.String());
            AlterColumn("dbo.Persons", "UserName", c => c.String());
            AlterColumn("dbo.Persons", "dateBirth", c => c.String());
            AlterColumn("dbo.Persons", "TrIDNumber", c => c.String());
            AlterColumn("dbo.Persons", "Phone", c => c.String());
            AlterColumn("dbo.Persons", "Email", c => c.String());
            AlterColumn("dbo.Persons", "Surname", c => c.String());
            AlterColumn("dbo.Persons", "Name", c => c.String());
        }
    }
}
