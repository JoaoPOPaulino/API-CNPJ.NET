namespace API.Data
{
    using API.Models;
    using Microsoft.EntityFrameworkCore;
    public class CnpjDbContext : DbContext
    {
        public CnpjDbContext(DbContextOptions<CnpjDbContext> opt) : base(opt) { }
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Establishment> Establishments => Set<Establishment>();
        public DbSet<Partner> Partners => Set<Partner>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Company>()
              .HasIndex(c => c.CnpjRaiz);

            mb.Entity<Company>()
              .HasOne(c => c.Estabelecimento)
              .WithOne(e => e.Company)
              .HasForeignKey<Establishment>(e => e.CompanyId);

            mb.Entity<Partner>()
              .HasOne(p => p.Company)
              .WithMany(c => c.Socios)
              .HasForeignKey(p => p.CompanyId);
        }
    }
}
   