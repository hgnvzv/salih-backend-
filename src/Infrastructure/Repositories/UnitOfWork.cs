using Microsoft.EntityFrameworkCore.Storage;
using RestaurantWasteSolution.Application.Interfaces;
using RestaurantWasteSolution.Domain.Entities;
using RestaurantWasteSolution.Infrastructure.Data;

namespace RestaurantWasteSolution.Infrastructure.Repositories
{
    /// <summary>
    /// Unit of Work implementation for transaction management.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public IRepository<User> Users { get; }
        public IRepository<Restaurant> Restaurants { get; }
        public IRepository<Listing> Listings { get; }
        public IRepository<Order> Orders { get; }
        public IRepository<OrderItem> OrderItems { get; }
        public IRepository<OrderStatusHistory> OrderStatusHistories { get; }
        public IRepository<Payment> Payments { get; }
        public IRepository<Review> Reviews { get; }
        public IRepository<Report> Reports { get; }
        public IRepository<AuditLog> AuditLogs { get; }
        public IRepository<Notification> Notifications { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            
            Users = new Repository<User>(context);
            Restaurants = new Repository<Restaurant>(context);
            Listings = new Repository<Listing>(context);
            Orders = new Repository<Order>(context);
            OrderItems = new Repository<OrderItem>(context);
            OrderStatusHistories = new Repository<OrderStatusHistory>(context);
            Payments = new Repository<Payment>(context);
            Reviews = new Repository<Review>(context);
            Reports = new Repository<Report>(context);
            AuditLogs = new Repository<AuditLog>(context);
            Notifications = new Repository<Notification>(context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
