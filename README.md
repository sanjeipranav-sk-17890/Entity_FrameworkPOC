# Entity Framework Core Playground - .NET 10 WinUI Application

A comprehensive demonstration of Entity Framework Core 10.0 features in a .NET 10 desktop application using WinUI 3 (Windows App SDK).

## 🎯 Project Overview

This POC (Proof of Concept) showcases Entity Framework Core capabilities from basic CRUD operations to advanced enterprise-level scenarios, all within a modern WinUI 3 application with real-time metrics tracking.

## ✨ Features

### Core EF Core Demonstrations
- **Basic CRUD Operations**: Create, Read, Update, Delete with Customer entities
- **Advanced Queries**: Complex LINQ queries, filtering, sorting, and projections
- **Relationship Mapping**: 
  - One-to-One: Customer ↔ CustomerAddress
  - One-to-Many: Customer ↔ Orders, Order ↔ OrderItems
  - Many-to-Many: Product ↔ Category
- **Bulk Operations**: High-performance bulk inserts (1,000-100,000 records)
- **Transaction Management**: ACID transactions with rollback scenarios
- **Performance Optimization**: 
  - AsNoTracking queries
  - Compiled queries
  - Connection pooling
- **Raw SQL Queries**: Direct SQL execution with EF Core
- **Change Tracking**: Entity state management and modification tracking

### Performance & Metrics
- **Real-time Metrics**: Every operation tracks:
  - Execution time (milliseconds)
  - Records affected
  - Memory usage (bytes/KB)
  - Timestamp
- **Performance Comparison**: Side-by-side comparison of tracked vs. no-tracking queries
- **Throughput Measurement**: Records per second for bulk operations
- **Memory Profiling**: GC memory usage monitoring

### Enterprise Features
- **Heavy Workload Testing**: Simulate enterprise scenarios with thousands of records
- **Concurrent Operations**: Multi-threading support
- **Database Management**: Initialize, clear, and reset database
- **Error Handling**: Comprehensive exception handling with user-friendly messages

### UI Features
- **Modern WinUI 3 Interface**: Fluent Design System
- **Multiple Pages**:
  - Dashboard: Overview and quick stats
  - CRUD Operations: Interactive customer management
  - Advanced Queries: Complex query playground
  - Bulk Operations: Mass data operations with progress tracking
  - Performance: Query optimization comparisons
  - Metrics: Real-time operation history and analytics
- **Responsive Design**: Adaptive layouts
- **Dark/Light Theme Support**: System theme integration

### AOT Compilation Support
- **Native AOT Ready**: Configured for ahead-of-time compilation
- **PublishAOT Setting**: Can be enabled in project file
- **Startup Performance**: Reduced startup time with AOT
- **Memory Efficiency**: Lower memory footprint

## 🏗️ Architecture

### Project Structure
```
EFCorePlayground/
├── Models/                      # Entity models
│   ├── Customer.cs             # Customer entity
│   ├── Order.cs                # Order entity  
│   ├── Product.cs              # Product entity
│   ├── Category.cs             # Category entity
│   ├── CustomerAddress.cs      # Address entity (1-to-1)
│   ├── OrderItem.cs            # Order line items
│   └── ProductCategory.cs      # Many-to-many join table
├── Data/
│   └── AppDbContext.cs         # EF Core DbContext with configurations
├── Services/
│   ├── EFCoreService.cs        # All EF Core operations
│   └── MetricsService.cs       # Performance metrics tracking
├── ViewModels/                  # MVVM pattern view models
│   ├── MainViewModel.cs
│   ├── CrudViewModel.cs
│   └── BulkOperationsViewModel.cs
├── Views/                       # XAML pages
│   ├── DashboardPage.xaml
│   ├── CrudPage.xaml
│   ├── QueriesPage.xaml
│   ├── BulkOperationsPage.xaml
│   ├── PerformancePage.xaml
│   └── MetricsPage.xaml
├── Converters/                  # Value converters
├── App.xaml                     # Application resources
└── MainWindow.xaml              # Main window with navigation
```

### Technology Stack
- **.NET 10.0**: Latest .NET framework
- **WinUI 3**: Windows App SDK 1.6
- **Entity Framework Core 10.0**: Latest EF Core
- **SQLite**: Lightweight database provider
- **CommunityToolkit.Mvvm**: MVVM helpers
- **CommunityToolkit.WinUI**: Additional UI controls

## 🚀 Getting Started

### Prerequisites
- **Windows 10** version 1809 (Build 17763) or later
- **Windows 11** recommended
- **.NET 10.0 SDK** or later
- **Visual Studio 2022** version 17.13 or later with:
  - .NET Desktop Development workload
  - Windows App SDK C# Templates
  - Windows 10/11 SDK

### Building the Project

1. **Clone the repository**:
   ```bash
   git clone https://github.com/sanjeipranav-sk-17890/Entity_FrameworkPOC.git
   cd Entity_FrameworkPOC
   ```

2. **Open the solution**:
   ```bash
   # Open in Visual Studio
   start EFCorePlayground.sln
   
   # Or use command line
   dotnet restore EFCorePlayground.sln
   ```

3. **Build the project**:
   ```bash
   dotnet build EFCorePlayground.sln --configuration Release
   ```
   
   > **Note**: This project requires Windows to build due to WinUI 3 dependencies and XAML compilation. It cannot be built on Linux/macOS.

4. **Run the application**:
   - Press F5 in Visual Studio, or
   - Run from command line:
     ```bash
     dotnet run --project src/EFCorePlayground/EFCorePlayground.csproj
     ```

### Database Location
The SQLite database is created at:
```
%LOCALAPPDATA%\EFCorePlayground\efcore_playground.db
```

## 📊 Usage Examples

### 1. Basic CRUD Operations
Navigate to **CRUD Operations** page:
- Create new customers with validation
- View all customers with addresses
- Update customer information
- Delete customers (with cascade deletes)
- Real-time metrics display for each operation

### 2. Bulk Operations
Navigate to **Bulk Operations** page:
- Insert 1,000-100,000 customers in one operation
- Insert bulk products with random data
- Delete inactive customers in batch
- Monitor throughput (records/second)

### 3. Performance Testing
Navigate to **Performance** page:
- Compare tracked vs. no-tracking queries
- See execution time differences
- Memory usage comparison
- Performance improvement metrics

### 4. Advanced Queries
Navigate to **Advanced Queries** page:
- Customers with addresses (1-to-1 relationship)
- Products with categories (many-to-many)
- Orders with items (complex joins)
- Execute transactions with rollback
- Raw SQL queries

### 5. Metrics Dashboard
Navigate to **Metrics** page:
- View all executed operations
- Sort by execution time, memory usage
- Total operations count
- Average execution time
- Total records processed

## 🎮 Interactive Features

### Dashboard
- Quick statistics overview
- System information display
- Feature showcase cards
- Quick test button

### Real-time Updates
- Status bar shows last operation
- Memory usage updates every second
- Operation count badge
- Live metrics recording

## ⚙️ Configuration

### Enable AOT Compilation
Edit `EFCorePlayground.csproj`:
```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
</PropertyGroup>
```

Then publish:
```bash
dotnet publish -c Release -r win-x64
```

### Change Database Provider
To use a different database provider, update `AppDbContext.cs`:
```csharp
// For SQL Server
optionsBuilder.UseSqlServer("connection-string");

// For PostgreSQL
optionsBuilder.UseNpgsql("connection-string");
```

## 📈 Performance Benchmarks

Typical performance metrics (may vary by hardware):

| Operation | Records | Execution Time | Throughput |
|-----------|---------|----------------|------------|
| Single Insert | 1 | 2-5 ms | - |
| Bulk Insert | 1,000 | 200-400 ms | 2,500-5,000 rec/s |
| Bulk Insert | 10,000 | 2-4 sec | 2,500-5,000 rec/s |
| Select All (Tracked) | 1,000 | 50-100 ms | - |
| Select All (No Tracking) | 1,000 | 20-40 ms | - |
| Complex Join Query | - | 10-30 ms | - |

## 🧪 Testing Scenarios

### Basic Level
1. Create, update, and delete single records
2. Query with filtering and sorting
3. Simple relationships

### Intermediate Level
4. Bulk operations (1,000 records)
5. Transactions with multiple operations
6. Complex queries with joins

### Advanced Level
7. Heavy workload (10,000+ records)
8. Performance comparisons
9. Raw SQL execution
10. Concurrent operations

## 🔧 Troubleshooting

### Database Issues
- **Database locked**: Close all connections and restart the app
- **Migration errors**: Delete the database file and restart
- **Seed data issues**: Use "Clear DB" button in the UI

### Build Issues
- **XAML compilation errors**: Ensure you're on Windows with Windows SDK installed
- **Package restore fails**: Run `dotnet restore` explicitly
- **Missing dependencies**: Install Visual Studio with Windows App SDK templates

## 📝 Key Code Examples

### Creating a Customer with Address (Transaction)
```csharp
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    var customer = new Customer { Name = "John Doe", Email = "john@example.com" };
    _context.Customers.Add(customer);
    await _context.SaveChangesAsync();
    
    var address = new CustomerAddress { 
        CustomerId = customer.Id, 
        Street = "123 Main St" 
    };
    _context.CustomerAddresses.Add(address);
    await _context.SaveChangesAsync();
    
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

### Bulk Insert with Performance Tracking
```csharp
var sw = Stopwatch.StartNew();
var customers = Enumerable.Range(1, 10000)
    .Select(i => new Customer { Name = $"Customer {i}", Email = $"user{i}@example.com" })
    .ToList();

await _context.Customers.AddRangeAsync(customers);
var recordsAffected = await _context.SaveChangesAsync();
sw.Stop();

var throughput = recordsAffected / (sw.ElapsedMilliseconds / 1000.0);
Console.WriteLine($"Inserted {recordsAffected} records in {sw.ElapsedMilliseconds}ms");
Console.WriteLine($"Throughput: {throughput:N0} records/second");
```

## 🎯 Learning Objectives

This POC demonstrates:
1. ✅ Complete EF Core feature set
2. ✅ MVVM pattern in WinUI
3. ✅ Performance optimization techniques
4. ✅ Enterprise-level data operations
5. ✅ Real-time metrics and monitoring
6. ✅ Modern UI/UX with Fluent Design
7. ✅ AOT compilation readiness
8. ✅ Best practices for desktop apps

## 🤝 Contributing

This is a proof-of-concept project. Feel free to:
- Report issues
- Suggest improvements
- Add new EF Core features
- Enhance UI/UX

## 📄 License

This project is for educational and demonstration purposes.

## 👤 Author

Created as a POC for Entity Framework Core capabilities in .NET 10 desktop applications.

---

**Note**: This application showcases Entity Framework Core features and is designed to run on Windows with WinUI 3. For cross-platform EF Core demonstrations, consider using Console, ASP.NET Core, or Avalonia applications.