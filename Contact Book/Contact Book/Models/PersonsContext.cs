using System.Data.Entity;
namespace Contact_Book.Models
{
    public class PersonsContext : DbContext
    {
        public PersonsContext() : base("name=PersonsContext")
        {

        }
        public virtual DbSet<Persons> Persons { get; set; }
    }
}