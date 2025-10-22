using Microsoft.EntityFrameworkCore;
using StudentPaymentApi.Models;

namespace StudentPaymentApi
{
    public class DataContext : DbContext
    {
        public DbSet<PriceList> PriceLists { get; set; }
        public DbSet<Student> Students { get; set; }

        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Specialty)
                .WithMany()
                .HasForeignKey(s => s.SpecialtyCode)
                .HasPrincipalKey(p => p.SpecialtyCode);
        }
    }
}
