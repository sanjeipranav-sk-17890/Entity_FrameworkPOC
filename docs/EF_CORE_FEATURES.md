# Entity Framework Core Features Demonstrated

This document details all Entity Framework Core features showcased in this application.

## 📚 Table of Contents
1. [Basic Operations](#basic-operations)
2. [Relationships](#relationships)
3. [Querying](#querying)
4. [Performance](#performance)
5. [Advanced Features](#advanced-features)
6. [Enterprise Patterns](#enterprise-patterns)

---

## Basic Operations

### Create (Insert)
- **Single Insert**: Add one entity at a time
- **Bulk Insert**: AddRange for multiple entities
- **Related Entities**: Insert with navigation properties

**Code Example**:
```csharp
// Single insert
var customer = new Customer { Name = "John Doe", Email = "john@example.com" };
_context.Customers.Add(customer);
await _context.SaveChangesAsync();

// Bulk insert
var customers = new List<Customer>();
for (int i = 0; i < 1000; i++)
{
    customers.Add(new Customer { Name = $"Customer {i}" });
}
_context.Customers.AddRange(customers);
await _context.SaveChangesAsync();
```

### Read (Query)
- **Get All**: ToListAsync()
- **Find by ID**: FindAsync()
- **Filtered Query**: Where() with conditions
- **Include Related**: Include() and ThenInclude()

**Code Example**:
```csharp
// Get all customers
var customers = await _context.Customers.ToListAsync();

// Find by ID
var customer = await _context.Customers.FindAsync(customerId);

// Filtered with includes
var activeCustomers = await _context.Customers
    .Where(c => c.IsActive)
    .Include(c => c.Orders)
    .Include(c => c.Address)
    .ToListAsync();
```

### Update
- **Single Update**: Modify properties and SaveChanges
- **Bulk Update**: Update multiple entities
- **Partial Update**: Only modified properties

**Code Example**:
```csharp
var customer = await _context.Customers.FindAsync(id);
customer.Name = "Updated Name";
customer.LastModifiedDate = DateTime.Now;
await _context.SaveChangesAsync();
```

### Delete
- **Single Delete**: Remove one entity
- **Cascade Delete**: Automatically delete related entities
- **Bulk Delete**: RemoveRange for multiple entities

**Code Example**:
```csharp
// Single delete
var customer = await _context.Customers.FindAsync(id);
_context.Customers.Remove(customer);
await _context.SaveChangesAsync();

// Bulk delete with filter
var inactiveCustomers = await _context.Customers
    .Where(c => !c.IsActive)
    .ToListAsync();
_context.Customers.RemoveRange(inactiveCustomers);
await _context.SaveChangesAsync();
```

---

## Relationships

### One-to-One
**Example**: Customer ↔ CustomerAddress

```csharp
// Configuration
entity.HasOne(e => e.Address)
    .WithOne(e => e.Customer)
    .HasForeignKey<CustomerAddress>(e => e.CustomerId);

// Usage
var customer = await _context.Customers
    .Include(c => c.Address)
    .FirstAsync();
```

### One-to-Many
**Example**: Customer → Orders

```csharp
// Configuration
entity.HasMany(e => e.Orders)
    .WithOne(e => e.Customer)
    .HasForeignKey(e => e.CustomerId);

// Usage
var customer = await _context.Customers
    .Include(c => c.Orders)
    .FirstAsync();
```

### Many-to-Many
**Example**: Product ↔ Category

```csharp
// Configuration (explicit join table)
entity.HasKey(e => new { e.ProductId, e.CategoryId });
entity.HasOne(e => e.Product)
    .WithMany(e => e.ProductCategories)
    .HasForeignKey(e => e.ProductId);
entity.HasOne(e => e.Category)
    .WithMany(e => e.ProductCategories)
    .HasForeignKey(e => e.CategoryId);

// Usage
var products = await _context.Products
    .Include(p => p.ProductCategories)
        .ThenInclude(pc => pc.Category)
    .ToListAsync();
```

---

## Querying

### LINQ Queries
```csharp
// Where
var results = await _context.Customers
    .Where(c => c.Name.Contains("John"))
    .ToListAsync();

// OrderBy
var sorted = await _context.Customers
    .OrderBy(c => c.Name)
    .ThenByDescending(c => c.CreatedDate)
    .ToListAsync();

// Select (Projection)
var names = await _context.Customers
    .Select(c => c.Name)
    .ToListAsync();

// GroupBy
var grouped = await _context.Orders
    .GroupBy(o => o.Status)
    .Select(g => new { Status = g.Key, Count = g.Count() })
    .ToListAsync();
```

### Complex Queries
```csharp
// Multiple joins
var orders = await _context.Orders
    .Include(o => o.Customer)
        .ThenInclude(c => c.Address)
    .Include(o => o.OrderItems)
        .ThenInclude(oi => oi.Product)
    .Where(o => o.OrderDate > DateTime.Now.AddDays(-30))
    .ToListAsync();

// Aggregations
var totalRevenue = await _context.Orders
    .Where(o => o.Status == OrderStatus.Delivered)
    .SumAsync(o => o.TotalAmount);

var averageOrderValue = await _context.Orders
    .AverageAsync(o => o.TotalAmount);
```

### Raw SQL
```csharp
// Raw SQL query
var customers = await _context.Customers
    .FromSqlRaw("SELECT * FROM Customers WHERE IsActive = 1")
    .ToListAsync();

// With parameters
var status = OrderStatus.Pending;
var orders = await _context.Orders
    .FromSqlInterpolated($"SELECT * FROM Orders WHERE Status = {status}")
    .ToListAsync();
```

---

## Performance

### No Tracking
```csharp
// Read-only queries (faster)
var customers = await _context.Customers
    .AsNoTracking()
    .ToListAsync();

// Performance gain: 30-50% faster for read operations
```

### Compiled Queries
```csharp
private static readonly Func<AppDbContext, int, Customer> GetCustomerById =
    EF.CompileQuery((AppDbContext context, int id) =>
        context.Customers.Single(c => c.Id == id));

// Usage
var customer = GetCustomerById(_context, customerId);
// First call compiles, subsequent calls use cached compiled version
```

### Batch Operations
```csharp
// Efficient bulk insert
var customers = Enumerable.Range(1, 10000)
    .Select(i => new Customer { Name = $"Customer {i}" })
    .ToList();

_context.Customers.AddRange(customers);
await _context.SaveChangesAsync(); // Single database round-trip
```

### Connection Pooling
```csharp
// Automatic in EF Core
// Reuses database connections for better performance
```

---

## Advanced Features

### Transactions
```csharp
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    // Multiple operations
    _context.Customers.Add(customer);
    await _context.SaveChangesAsync();
    
    _context.Orders.Add(order);
    await _context.SaveChangesAsync();
    
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

### Change Tracking
```csharp
// Track entity state
var entry = _context.Entry(customer);
Console.WriteLine(entry.State); // Added, Modified, Deleted, Unchanged

// Detect changes
_context.ChangeTracker.DetectChanges();

// Get modified properties
var modifiedProperties = entry.Properties
    .Where(p => p.IsModified)
    .Select(p => p.Metadata.Name);
```

### Concurrency Control
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    [Timestamp]
    public byte[] RowVersion { get; set; } // Concurrency token
}

// Handling conflicts
try
{
    await _context.SaveChangesAsync();
}
catch (DbUpdateConcurrencyException ex)
{
    // Handle conflict
    var entry = ex.Entries.First();
    var databaseValues = await entry.GetDatabaseValuesAsync();
    // Resolve conflict logic
}
```

### Migrations
```bash
# Create migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update

# Generate SQL script
dotnet ef migrations script
```

### Seeding Data
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Category>().HasData(
        new Category { Id = 1, Name = "Electronics" },
        new Category { Id = 2, Name = "Clothing" }
    );
}
```

---

## Enterprise Patterns

### Repository Pattern
```csharp
public interface IRepository<T> where T : class
{
    Task<T> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}
```

### Unit of Work
```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    
    public IRepository<Customer> Customers { get; }
    public IRepository<Order> Orders { get; }
    
    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
```

### Specification Pattern
```csharp
public class ActiveCustomersSpec : ISpecification<Customer>
{
    public Expression<Func<Customer, bool>> Criteria => 
        c => c.IsActive;
    
    public List<Expression<Func<Customer, object>>> Includes => 
        new() { c => c.Orders, c => c.Address };
}
```

---

## Performance Metrics Tracked

For every operation, the application tracks:
- **Execution Time**: Milliseconds to complete
- **Records Affected**: Number of entities modified
- **Memory Usage**: Bytes allocated during operation
- **Success/Failure**: Operation result
- **Timestamp**: When operation occurred

This comprehensive demonstration covers Entity Framework Core from basic CRUD to advanced enterprise patterns!