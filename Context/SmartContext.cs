using Microsoft.EntityFrameworkCore;
using SmartDairy.Entities;
using SmartDairy.Models;

namespace SmartDairy.Context
{
    public class SmartContext : DbContext
    {
        public SmartContext(DbContextOptions<SmartContext> options) : base(options)
        {
        }
        public DbSet<Farmer> Farmers { get; set; }
        public DbSet<MilkCollection> MilkCollections { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MilkCollection>()
                .HasOne(m => m.Farmer)
                .WithMany(f => f.MilkCollections)
                .HasForeignKey(m => m.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
            public DbSet<Payment> Payments { get; set; }
             public DbSet<User> Users { get; set; }

    }
}