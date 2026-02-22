using RestaurantWasteSolution.Domain.Entities;

namespace RestaurantWasteSolution.Application.Interfaces
{
    /// <summary>
    /// Unit of Work pattern for transaction management.
    /// Business Context: Ensures atomic operations across multiple repositories.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<Restaurant> Restaurants { get; }
        IRepository<Listing> Listings { get; }
        IRepository<Order> Orders { get; }
        IRepository<OrderItem> OrderItems { get; }
        IRepository<OrderStatusHistory> OrderStatusHistories { get; }
        IRepository<Payment> Payments { get; }
        IRepository<Review> Reviews { get; }
        IRepository<Report> Reports { get; }
        IRepository<AuditLog> AuditLogs { get; }
        IRepository<Notification> Notifications { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
