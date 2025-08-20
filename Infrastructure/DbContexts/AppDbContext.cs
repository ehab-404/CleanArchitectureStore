using Microsoft.EntityFrameworkCore;

using testRestApi.Entities;
using testRestApi.DomainServices;

namespace testRestApi.DbContexts
{
    public class AppDbContext : DbContext
    {

       private readonly AuditSaveChangesInterceptor _auditInterceptor;


        public AppDbContext(DbContextOptions<AppDbContext> options
            ,AuditSaveChangesInterceptor auditInterceptor) : base(options)
        {
            _auditInterceptor = auditInterceptor;



        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InfrastructureTransaction>()
                .Property(t => t.Id)
                .ValueGeneratedOnAdd();
        }

        public DbSet<InfrastructureTransaction> InfrastructureTransactions { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsbuilder)
        {
            //optionsbuilder.AddInterceptors(_auditInterceptor);
            optionsbuilder.AddInterceptors(new AuditSaveChangesInterceptor());


        }



        public DbSet<Category> categories { get; set; }
        public DbSet<Item> items { get; set; }

    }
}




