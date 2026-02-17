using EFCorePlayground.Data;
using EFCorePlayground.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EFCorePlayground.Services;

/// <summary>
/// Service for Entity Framework operations with metrics tracking
/// </summary>
public class EFCoreService
{
    private readonly AppDbContext _context;
    private readonly MetricsService _metricsService;

    public EFCoreService(AppDbContext context, MetricsService metricsService)
    {
        _context = context;
        _metricsService = metricsService;
    }

    #region Basic CRUD Operations

    public async Task<(bool Success, string Message, int RecordsAffected, long ExecutionTimeMs)> CreateCustomerAsync(Customer customer)
    {
        _metricsService.StartOperation("CreateCustomer");
        var sw = Stopwatch.StartNew();
        
        try
        {
            _context.Customers.Add(customer);
            var recordsAffected = await _context.SaveChangesAsync();
            sw.Stop();
            
            _metricsService.RecordOperation("CreateCustomer", sw.ElapsedMilliseconds, recordsAffected, true);
            return (true, $"Customer created successfully with ID: {customer.Id}", recordsAffected, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("CreateCustomer", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (false, $"Error: {ex.Message}", 0, sw.ElapsedMilliseconds);
        }
    }

    public async Task<(List<Customer> Customers, long ExecutionTimeMs)> GetAllCustomersAsync()
    {
        _metricsService.StartOperation("GetAllCustomers");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var customers = await _context.Customers
                .Include(c => c.Address)
                .Include(c => c.Orders)
                .ToListAsync();
            
            sw.Stop();
            _metricsService.RecordOperation("GetAllCustomers", sw.ElapsedMilliseconds, customers.Count, true);
            return (customers, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("GetAllCustomers", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (new List<Customer>(), sw.ElapsedMilliseconds);
        }
    }

    public async Task<(bool Success, string Message, int RecordsAffected, long ExecutionTimeMs)> UpdateCustomerAsync(Customer customer)
    {
        _metricsService.StartOperation("UpdateCustomer");
        var sw = Stopwatch.StartNew();
        
        try
        {
            customer.LastModifiedDate = DateTime.Now;
            _context.Customers.Update(customer);
            var recordsAffected = await _context.SaveChangesAsync();
            sw.Stop();
            
            _metricsService.RecordOperation("UpdateCustomer", sw.ElapsedMilliseconds, recordsAffected, true);
            return (true, "Customer updated successfully", recordsAffected, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("UpdateCustomer", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (false, $"Error: {ex.Message}", 0, sw.ElapsedMilliseconds);
        }
    }

    public async Task<(bool Success, string Message, int RecordsAffected, long ExecutionTimeMs)> DeleteCustomerAsync(int customerId)
    {
        _metricsService.StartOperation("DeleteCustomer");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null)
            {
                sw.Stop();
                return (false, "Customer not found", 0, sw.ElapsedMilliseconds);
            }

            _context.Customers.Remove(customer);
            var recordsAffected = await _context.SaveChangesAsync();
            sw.Stop();
            
            _metricsService.RecordOperation("DeleteCustomer", sw.ElapsedMilliseconds, recordsAffected, true);
            return (true, "Customer deleted successfully", recordsAffected, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("DeleteCustomer", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (false, $"Error: {ex.Message}", 0, sw.ElapsedMilliseconds);
        }
    }

    #endregion

    #region Advanced Queries

    public async Task<(List<Customer> Customers, long ExecutionTimeMs)> GetCustomersWithFilterAsync(string searchTerm)
    {
        _metricsService.StartOperation("GetCustomersWithFilter");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var customers = await _context.Customers
                .Where(c => c.Name.Contains(searchTerm) || 
                           (c.Email != null && c.Email.Contains(searchTerm)))
                .Include(c => c.Address)
                .OrderBy(c => c.Name)
                .ToListAsync();
            
            sw.Stop();
            _metricsService.RecordOperation("GetCustomersWithFilter", sw.ElapsedMilliseconds, customers.Count, true);
            return (customers, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("GetCustomersWithFilter", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (new List<Customer>(), sw.ElapsedMilliseconds);
        }
    }

    public async Task<(List<Product> Products, long ExecutionTimeMs)> GetProductsWithCategoriesAsync()
    {
        _metricsService.StartOperation("GetProductsWithCategories");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var products = await _context.Products
                .Include(p => p.ProductCategories)
                    .ThenInclude(pc => pc.Category)
                .Where(p => p.IsActive)
                .ToListAsync();
            
            sw.Stop();
            _metricsService.RecordOperation("GetProductsWithCategories", sw.ElapsedMilliseconds, products.Count, true);
            return (products, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("GetProductsWithCategories", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (new List<Product>(), sw.ElapsedMilliseconds);
        }
    }

    public async Task<(List<Order> Orders, long ExecutionTimeMs)> GetOrdersWithDetailsAsync()
    {
        _metricsService.StartOperation("GetOrdersWithDetails");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            
            sw.Stop();
            _metricsService.RecordOperation("GetOrdersWithDetails", sw.ElapsedMilliseconds, orders.Count, true);
            return (orders, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("GetOrdersWithDetails", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (new List<Order>(), sw.ElapsedMilliseconds);
        }
    }

    #endregion

    #region Bulk Operations

    public async Task<(bool Success, string Message, int RecordsAffected, long ExecutionTimeMs)> BulkInsertCustomersAsync(int count)
    {
        _metricsService.StartOperation("BulkInsertCustomers");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var customers = new List<Customer>();
            for (int i = 0; i < count; i++)
            {
                customers.Add(new Customer
                {
                    Name = $"Bulk Customer {i + 1}",
                    Email = $"bulk{i + 1}@example.com",
                    Phone = $"555-{i:D4}",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                });
            }

            await _context.Customers.AddRangeAsync(customers);
            var recordsAffected = await _context.SaveChangesAsync();
            sw.Stop();
            
            _metricsService.RecordOperation("BulkInsertCustomers", sw.ElapsedMilliseconds, recordsAffected, true);
            return (true, $"Successfully inserted {recordsAffected} customers", recordsAffected, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("BulkInsertCustomers", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (false, $"Error: {ex.Message}", 0, sw.ElapsedMilliseconds);
        }
    }

    public async Task<(bool Success, string Message, int RecordsAffected, long ExecutionTimeMs)> BulkInsertProductsAsync(int count)
    {
        _metricsService.StartOperation("BulkInsertProducts");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var products = new List<Product>();
            var random = new Random();
            
            for (int i = 0; i < count; i++)
            {
                products.Add(new Product
                {
                    Name = $"Bulk Product {i + 1}",
                    Description = $"Description for bulk product {i + 1}",
                    Price = (decimal)(random.NextDouble() * 1000),
                    StockQuantity = random.Next(1, 1000),
                    SKU = $"BULK-{i:D6}",
                    IsActive = true
                });
            }

            await _context.Products.AddRangeAsync(products);
            var recordsAffected = await _context.SaveChangesAsync();
            sw.Stop();
            
            _metricsService.RecordOperation("BulkInsertProducts", sw.ElapsedMilliseconds, recordsAffected, true);
            return (true, $"Successfully inserted {recordsAffected} products", recordsAffected, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("BulkInsertProducts", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (false, $"Error: {ex.Message}", 0, sw.ElapsedMilliseconds);
        }
    }

    public async Task<(bool Success, string Message, int RecordsAffected, long ExecutionTimeMs)> BulkDeleteInactiveCustomersAsync()
    {
        _metricsService.StartOperation("BulkDeleteInactiveCustomers");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var inactiveCustomers = await _context.Customers
                .Where(c => !c.IsActive)
                .ToListAsync();

            _context.Customers.RemoveRange(inactiveCustomers);
            var recordsAffected = await _context.SaveChangesAsync();
            sw.Stop();
            
            _metricsService.RecordOperation("BulkDeleteInactiveCustomers", sw.ElapsedMilliseconds, recordsAffected, true);
            return (true, $"Successfully deleted {recordsAffected} inactive customers", recordsAffected, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("BulkDeleteInactiveCustomers", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (false, $"Error: {ex.Message}", 0, sw.ElapsedMilliseconds);
        }
    }

    #endregion

    #region Performance & Advanced Features

    public async Task<(List<Customer> Customers, long ExecutionTimeMs)> GetCustomersNoTrackingAsync()
    {
        _metricsService.StartOperation("GetCustomersNoTracking");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .ToListAsync();
            
            sw.Stop();
            _metricsService.RecordOperation("GetCustomersNoTracking", sw.ElapsedMilliseconds, customers.Count, true);
            return (customers, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("GetCustomersNoTracking", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (new List<Customer>(), sw.ElapsedMilliseconds);
        }
    }

    public async Task<(bool Success, string Message, long ExecutionTimeMs)> ExecuteTransactionAsync()
    {
        _metricsService.StartOperation("ExecuteTransaction");
        var sw = Stopwatch.StartNew();
        
        try
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var customer = new Customer
                {
                    Name = "Transaction Test Customer",
                    Email = $"trans{Guid.NewGuid()}@example.com",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                var address = new CustomerAddress
                {
                    CustomerId = customer.Id,
                    Street = "123 Transaction St",
                    City = "Test City",
                    State = "TS",
                    ZipCode = "12345",
                    Country = "USA"
                };

                _context.CustomerAddresses.Add(address);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                sw.Stop();
                
                _metricsService.RecordOperation("ExecuteTransaction", sw.ElapsedMilliseconds, 2, true);
                return (true, "Transaction completed successfully", sw.ElapsedMilliseconds);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("ExecuteTransaction", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (false, $"Error: {ex.Message}", sw.ElapsedMilliseconds);
        }
    }

    public async Task<(int Count, long ExecutionTimeMs)> GetCustomerCountAsync()
    {
        _metricsService.StartOperation("GetCustomerCount");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var count = await _context.Customers.CountAsync();
            sw.Stop();
            
            _metricsService.RecordOperation("GetCustomerCount", sw.ElapsedMilliseconds, count, true);
            return (count, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("GetCustomerCount", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (0, sw.ElapsedMilliseconds);
        }
    }

    public async Task<(List<dynamic> Results, long ExecutionTimeMs)> ExecuteRawSqlQueryAsync()
    {
        _metricsService.StartOperation("ExecuteRawSqlQuery");
        var sw = Stopwatch.StartNew();
        
        try
        {
            var results = await _context.Customers
                .FromSqlRaw("SELECT * FROM Customers WHERE IsActive = 1")
                .ToListAsync();
            
            sw.Stop();
            _metricsService.RecordOperation("ExecuteRawSqlQuery", sw.ElapsedMilliseconds, results.Count, true);
            return (results.Cast<dynamic>().ToList(), sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _metricsService.RecordOperation("ExecuteRawSqlQuery", sw.ElapsedMilliseconds, 0, false, ex.Message);
            return (new List<dynamic>(), sw.ElapsedMilliseconds);
        }
    }

    #endregion

    #region Database Management

    public async Task<(bool Success, string Message)> InitializeDatabaseAsync()
    {
        try
        {
            await _context.Database.EnsureCreatedAsync();
            return (true, "Database initialized successfully");
        }
        catch (Exception ex)
        {
            return (false, $"Error initializing database: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> ClearDatabaseAsync()
    {
        try
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.Database.EnsureCreatedAsync();
            return (true, "Database cleared and reinitialized successfully");
        }
        catch (Exception ex)
        {
            return (false, $"Error clearing database: {ex.Message}");
        }
    }

    #endregion
}
