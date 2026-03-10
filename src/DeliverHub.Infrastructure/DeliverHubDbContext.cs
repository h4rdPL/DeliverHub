using DeliverHub.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace DeliverHub.Infrastructure
{
    public class DeliverHubDbContext : DbContext
    {
        public DeliverHubDbContext(DbContextOptions<DeliverHubDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);

                entity.Property(o => o.PickupAddress)
                      .IsRequired()
                      .HasMaxLength(250);

                entity.Property(o => o.DeliveryAddress)
                      .IsRequired()
                      .HasMaxLength(250);

                entity.Property(o => o.Status)
                      .HasConversion<string>() 
                      .IsRequired();

                entity.Property(o => o.Priority)
                      .HasConversion<string>() 
                      .IsRequired();

                entity.Property(o => o.PlannedDeliveryTime)
                      .IsRequired();

                entity.HasMany(o => o.History)
                      .WithOne()
                      .HasForeignKey(h => h.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<OrderStatusHistory>(entity =>
            {
                entity.HasKey(h => h.Id);

                entity.Property(h => h.Status)
                      .HasConversion<string>()
                      .IsRequired();

                entity.Property(h => h.ChangedAt)
                      .IsRequired();

                entity.Property(h => h.ChangedBy)
                      .HasMaxLength(50);
            });
        }
    }
}