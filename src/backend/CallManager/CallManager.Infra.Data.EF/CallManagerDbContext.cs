using CallManager.Domain.Entities;
using CallManager.Infra.Data.EF.Mapping;
using Microsoft.EntityFrameworkCore;

namespace CallManager.Infra.Data.EF
{
    public class CallManagerDbContext : DbContext
    {
        public CallManagerDbContext(DbContextOptions<CallManagerDbContext> option) : base(option)
        {
        }

        //Aqui esse DbSet representa a tabela TaskManager no banco de dados, permitindo realizar operações CRUD (Create, Read, Update, Delete) nessa entidade.
        public DbSet<Ticket> Ticket => Set<Ticket>();

        public DbSet<City> City => Set<City>();
        public DbSet<State> State => Set<State>();

        public DbSet<Company> Company => Set<Company>();
        public DbSet<User> User => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanyMap).Assembly);
        }
    }
}