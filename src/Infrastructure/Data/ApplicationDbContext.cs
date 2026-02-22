using Microsoft.EntityFrameworkCore;
using RestaurantWasteSolution.Domain.Entities;
using RestaurantWasteSolution.Domain.Enums;

namespace RestaurantWasteSolution.Infrastructure.Data
{
    /// <summary>
    /// Entity Framework Core database context for the marketplace platform.
    /// Business Context: Central data access point with audit and soft-delete support.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Domain Entities
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Restaurant> Restaurants { get; set; } = null!;
        public DbSet<Listing> Listings { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<Report> Reports { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply entity configurations
            ConfigureUser(modelBuilder);
            ConfigureRestaurant(modelBuilder);
            ConfigureListing(modelBuilder);
            ConfigureOrder(modelBuilder);
            ConfigureOrderItem(modelBuilder);
            ConfigureOrderStatusHistory(modelBuilder);
            ConfigurePayment(modelBuilder);
            ConfigureReview(modelBuilder);
            ConfigureReport(modelBuilder);
            ConfigureAuditLog(modelBuilder);
            ConfigureNotification(modelBuilder);

            // Add global query filter for soft delete
            ApplySoftDeleteFilter(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.PhoneNumber).IsUnique();
                entity.HasIndex(e => e.Role);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.RefreshToken).IsUnique(false);

                entity.Property(e => e.Email).HasMaxLength(200);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.PasswordHash).HasMaxLength(500);
                entity.Property(e => e.FullName).HasMaxLength(200);
                entity.Property(e => e.PreferredLanguage).HasMaxLength(10);
                entity.Property(e => e.TimeZone).HasMaxLength(50);
                entity.Property(e => e.ProfileImageUrl).HasMaxLength(500);
                entity.Property(e => e.RefreshToken).HasMaxLength(500);
                entity.Property(e => e.EmailVerificationToken).HasMaxLength(500);
                entity.Property(e => e.PhoneVerificationCode).HasMaxLength(10);
                entity.Property(e => e.LastLoginIp).HasMaxLength(50);

                entity.HasOne(e => e.Restaurant)
                      .WithMany(r => r.Users)
                      .HasForeignKey(e => e.RestaurantId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private void ConfigureRestaurant(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.BusinessName);
                entity.HasIndex(e => e.VerificationStatus);
                entity.HasIndex(e => e.PremiumTier);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.City);
                entity.HasIndex(e => e.Country);
                entity.HasIndex(e => e.AverageRating);

                entity.Property(e => e.BusinessName).HasMaxLength(200);
                entity.Property(e => e.BusinessRegistrationNumber).HasMaxLength(100);
                entity.Property(e => e.TaxId).HasMaxLength(50);
                entity.Property(e => e.CuisineType).HasMaxLength(100);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.State).HasMaxLength(100);
                entity.Property(e => e.PostalCode).HasMaxLength(20);
                entity.Property(e => e.Country).HasMaxLength(2);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(200);
                entity.Property(e => e.Website).HasMaxLength(500);
                entity.Property(e => e.LogoUrl).HasMaxLength(500);
                entity.Property(e => e.CoverImageUrl).HasMaxLength(500);
                entity.Property(e => e.LicenseDocumentUrl).HasMaxLength(500);
                entity.Property(e => e.HealthCertificateUrl).HasMaxLength(500);
                entity.Property(e => e.VerificationRejectionReason).HasMaxLength(1000);
            });
        }

        private void ConfigureListing(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Listing>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.Type);
                entity.HasIndex(e => e.RestaurantId);
                entity.HasIndex(e => e.CurrentPrice);
                entity.HasIndex(e => e.ExpiresAt);
                entity.HasIndex(e => e.IsSponsored);
                entity.HasIndex(e => e.CreatedAt);

                // Composite index for searching active listings
                entity.HasIndex(e => new { e.Status, e.Type, e.CurrentPrice });

                entity.Property(e => e.Title).HasMaxLength(200);
                entity.Property(e => e.Unit).HasMaxLength(50);
                entity.Property(e => e.DietaryInfo).HasMaxLength(500);
                entity.Property(e => e.Allergens).HasMaxLength(500);
                entity.Property(e => e.StorageInstructions).HasMaxLength(500);
                entity.Property(e => e.Brand).HasMaxLength(200);
                entity.Property(e => e.Condition).HasMaxLength(50);
                entity.Property(e => e.PrimaryImageUrl).HasMaxLength(500);
                entity.Property(e => e.RejectionReason).HasMaxLength(1000);

                entity.HasOne(e => e.Restaurant)
                      .WithMany(r => r.Listings)
                      .HasForeignKey(e => e.RestaurantId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureOrder(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OrderNumber).IsUnique();
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.BuyerId);
                entity.HasIndex(e => e.SellerId);
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.TotalAmount);

                entity.Property(e => e.OrderNumber).HasMaxLength(50);
                entity.Property(e => e.Currency).HasMaxLength(3);
                entity.Property(e => e.DeliveryMethod).HasMaxLength(20);
                entity.Property(e => e.DeliveryAddress).HasMaxLength(1000);
                entity.Property(e => e.SpecialInstructions).HasMaxLength(1000);
                entity.Property(e => e.CancellationReason).HasMaxLength(1000);
                entity.Property(e => e.DisputeReason).HasMaxLength(2000);
                entity.Property(e => e.DisputeResolution).HasMaxLength(2000);
                entity.Property(e => e.CancelledBy).HasMaxLength(50);
                entity.Property(e => e.InternalNotes).HasMaxLength(2000);
                entity.Property(e => e.BuyerIpAddress).HasMaxLength(50);

                entity.HasOne(e => e.Buyer)
                      .WithMany(u => u.Orders)
                      .HasForeignKey(e => e.BuyerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Seller)
                      .WithMany(r => r.OrdersAsSeller)
                      .HasForeignKey(e => e.SellerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureOrderItem(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OrderId);
                entity.HasIndex(e => e.ListingId);

                entity.Property(e => e.Unit).HasMaxLength(50);
                entity.Property(e => e.ListingTitle).HasMaxLength(200);

                entity.HasOne(e => e.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Listing)
                      .WithMany(l => l.OrderItems)
                      .HasForeignKey(e => e.ListingId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureOrderStatusHistory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderStatusHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OrderId);
                entity.HasIndex(e => e.ChangedAt);

                entity.Property(e => e.Reason).HasMaxLength(1000);
                entity.Property(e => e.ChangedByName).HasMaxLength(200);
                entity.Property(e => e.IpAddress).HasMaxLength(50);

                entity.HasOne(e => e.Order)
                      .WithMany(o => o.StatusHistory)
                      .HasForeignKey(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigurePayment(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OrderId);
                entity.HasIndex(e => e.TransactionId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.RestaurantId);
                entity.HasIndex(e => e.CreatedAt);

                entity.Property(e => e.TransactionId).HasMaxLength(100);
                entity.Property(e => e.PaymentType).HasMaxLength(50);
                entity.Property(e => e.Currency).HasMaxLength(3);
                entity.Property(e => e.PaymentMethod).HasMaxLength(50);
                entity.Property(e => e.CardLastFour).HasMaxLength(4);
                entity.Property(e => e.CardBrand).HasMaxLength(50);
                entity.Property(e => e.ProcessorResponseCode).HasMaxLength(100);
                entity.Property(e => e.ProcessorResponseMessage).HasMaxLength(500);
                entity.Property(e => e.RefundReason).HasMaxLength(1000);
                entity.Property(e => e.IpAddress).HasMaxLength(50);

                entity.HasOne(e => e.Order)
                      .WithMany(o => o.Payments)
                      .HasForeignKey(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Restaurant)
                      .WithMany()
                      .HasForeignKey(e => e.RestaurantId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private void ConfigureReview(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OrderId).IsUnique();
                entity.HasIndex(e => e.ReviewerId);
                entity.HasIndex(e => e.RestaurantId);
                entity.HasIndex(e => e.Rating);
                entity.HasIndex(e => e.CreatedAt);

                entity.Property(e => e.Title).HasMaxLength(200);
                entity.Property(e => e.ModerationNotes).HasMaxLength(1000);
                entity.Property(e => e.RestaurantResponse).HasMaxLength(2000);

                entity.HasOne(e => e.Order)
                      .WithOne(o => o.Review)
                      .HasForeignKey<Review>(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Reviewer)
                      .WithMany(u => u.Reviews)
                      .HasForeignKey(e => e.ReviewerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Restaurant)
                      .WithMany(r => r.Reviews)
                      .HasForeignKey(e => e.RestaurantId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureReport(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Report>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ReporterId);
                entity.HasIndex(e => e.ReportedEntityType);
                entity.HasIndex(e => e.ReportedEntityId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.Priority);
                entity.HasIndex(e => e.CreatedAt);

                entity.Property(e => e.ReportedEntityType).HasMaxLength(50);
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Resolution).HasMaxLength(50);
                entity.Property(e => e.ResolutionNotes).HasMaxLength(2000);

                entity.HasOne(e => e.Reporter)
                      .WithMany(u => u.ReportsSubmitted)
                      .HasForeignKey(e => e.ReporterId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureAuditLog(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Action);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.EntityType);
                entity.HasIndex(e => e.EntityId);
                entity.HasIndex(e => e.Timestamp);
                entity.HasIndex(e => e.Success);

                entity.Property(e => e.EntityType).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.UserRole).HasMaxLength(50);
                entity.Property(e => e.IpAddress).HasMaxLength(50);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.RequestPath).HasMaxLength(500);
                entity.Property(e => e.HttpMethod).HasMaxLength(10);
                entity.Property(e => e.ErrorMessage).HasMaxLength(2000);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.AuditLogs)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private void ConfigureNotification(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Type);
                entity.HasIndex(e => e.IsRead);
                entity.HasIndex(e => e.CreatedAt);

                entity.Property(e => e.Type).HasMaxLength(100);
                entity.Property(e => e.Title).HasMaxLength(200);
                entity.Property(e => e.RelatedEntityType).HasMaxLength(100);
                entity.Property(e => e.ActionUrl).HasMaxLength(500);
                entity.Property(e => e.Channels).HasMaxLength(100);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Notifications)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ApplySoftDeleteFilter(ModelBuilder modelBuilder)
        {
            // Apply global query filter for soft delete on entities that support it
            modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Restaurant>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Listing>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Review>().HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
