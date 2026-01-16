using Microsoft.EntityFrameworkCore;
using SimpleCrud.Data.Models;


namespace SimpleCrud.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Compromisso> Compromissos { get; set; }


    }
}
