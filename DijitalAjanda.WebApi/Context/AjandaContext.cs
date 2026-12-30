using DijitalAjanda.WebApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace DijitalAjanda.WebApi.Context
{
    public class AjandaContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-JSHUUEK\\SQLEXPRESS;initial catalog=DijitalAjanda;integrated" +
                " security=true;TrustServerCertificate=true;");
        }
        public DbSet<Note>Notes { get; set; }
    }
}
