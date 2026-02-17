# Quick Start Guide

Get up and running with Entity Framework Core Playground in minutes!

## 🚀 Quick Setup (5 minutes)

### Step 1: Install Prerequisites
- Windows 10/11
- Visual Studio 2022 (17.13+) with .NET Desktop Development
- .NET 10.0 SDK

### Step 2: Clone and Build
```powershell
git clone https://github.com/sanjeipranav-sk-17890/Entity_FrameworkPOC.git
cd Entity_FrameworkPOC
dotnet restore
```

### Step 3: Open in Visual Studio
```powershell
start EFCorePlayground.sln
```

### Step 4: Run
Press **F5** in Visual Studio

## 🎯 Quick Tour

### 1. Dashboard (Home)
- See overview of features
- Quick statistics
- System information
- Click **"Run Quick Test"** to insert a test customer

### 2. CRUD Operations
Try these in order:
1. Click **"Refresh"** to load existing customers
2. Enter name, email, phone
3. Click **"Create New"** to add a customer
4. Select a customer from the list
5. Modify the fields
6. Click **"Update Selected"**
7. Select a customer and click **"Delete Selected"**

Watch the metrics update after each operation!

### 3. Bulk Operations
Test high-performance operations:
1. Set record count (start with 1,000)
2. Click **"Bulk Insert Customers"**
3. Watch the throughput metrics
4. Try 10,000 for enterprise-level testing

### 4. Advanced Queries
Explore complex queries:
- **"Customers with Addresses"**: One-to-one relationships
- **"Products with Categories"**: Many-to-many relationships
- **"Orders with Items"**: Complex joins
- **"Execute Transaction"**: ACID transactions
- **"Raw SQL Query"**: Direct SQL execution

### 5. Performance Comparison
Compare query optimizations:
1. Click **"With Tracking"** - baseline performance
2. Click **"No Tracking"** - optimized queries
3. Click **"Compare Both"** - see the difference
4. Notice the performance improvement (typically 2-3x faster)

### 6. Metrics Dashboard
View all operations:
- Total operations executed
- Average execution time
- Total records processed
- Detailed operation history

## 💡 Key Features to Try

### Feature 1: Real-time Metrics
Every operation shows:
- ⏱️ Execution time in milliseconds
- 📊 Records affected
- 💾 Memory usage

### Feature 2: Heavy Workload
Simulate enterprise scenarios:
1. Go to **Bulk Operations**
2. Set to **100,000** records
3. Click **"Bulk Insert Products"**
4. Watch performance metrics

Typical results: 10,000-20,000 records/second

### Feature 3: Relationship Handling
Automatic cascade operations:
1. Create a customer with address
2. Delete the customer
3. Address is automatically deleted

### Feature 4: Transaction Management
Safe multi-step operations:
1. Go to **Advanced Queries**
2. Click **"Execute Transaction"**
3. Creates customer + address atomically
4. Either both succeed or both fail

## 📊 Expected Performance

On a typical modern PC:
- Single insert: **2-5ms**
- Load 100 customers: **20-50ms**
- Bulk insert 1,000 records: **200-400ms**
- Bulk insert 10,000 records: **2-4 seconds**
- Complex query with joins: **10-30ms**

## 🎮 Interactive Scenarios

### Scenario 1: Basic CRUD (2 minutes)
1. Navigate to **CRUD Operations**
2. Create 3-5 customers
3. Update one customer's email
4. Delete one customer
5. Check metrics - should see 7-10 operations

### Scenario 2: Bulk Operations (3 minutes)
1. Navigate to **Bulk Operations**
2. Insert 1,000 customers
3. Insert 1,000 products
4. Check metrics for throughput rates

### Scenario 3: Performance Testing (2 minutes)
1. Navigate to **Performance**
2. Run "Compare Both"
3. Note the performance difference
4. Tracked queries are slower due to change tracking overhead

### Scenario 4: Complex Queries (2 minutes)
1. Navigate to **Advanced Queries**
2. Run each query type
3. Observe execution times
4. Note how joins affect performance

## 🐛 Quick Troubleshooting

**Database locked?**
- Close the app and restart

**No data showing?**
- Click "Initialize DB" button
- Click "Refresh" in CRUD Operations

**App won't start?**
- Check if you're on Windows
- Verify .NET 10 is installed: `dotnet --version`

**Build errors?**
- Ensure Windows SDK is installed
- Run: `dotnet restore --force`

## 📖 Learn More

- **Full Documentation**: See [README.md](../README.md)
- **Build Instructions**: See [BUILD_INSTRUCTIONS.md](BUILD_INSTRUCTIONS.md)
- **EF Core Features**: See [EF_CORE_FEATURES.md](EF_CORE_FEATURES.md)
- **AOT Compilation**: See [AOT_COMPILATION.md](AOT_COMPILATION.md)

## 🎓 Learning Path

### Beginner (Day 1)
✅ Basic CRUD operations  
✅ Simple queries  
✅ Understanding metrics  

### Intermediate (Day 2)
✅ Relationship handling  
✅ Bulk operations  
✅ Transactions  

### Advanced (Day 3)
✅ Performance optimization  
✅ Complex queries  
✅ Heavy workload testing  

### Expert (Day 4+)
✅ AOT compilation  
✅ Custom optimizations  
✅ Enterprise patterns  

## 🎯 Success Checklist

After 10 minutes, you should be able to:
- ✅ Create, read, update, delete customers
- ✅ Insert 1,000 records in under 1 second
- ✅ View real-time metrics for all operations
- ✅ Run complex queries with relationships
- ✅ Compare performance optimizations

## 🚀 Next Steps

1. **Explore all 6 pages** in the navigation
2. **Try different record counts** (100, 1K, 10K, 100K)
3. **Monitor metrics** for every operation
4. **Test edge cases** (empty inputs, large data)
5. **Read the documentation** for deeper understanding

## 💬 Common Questions

**Q: How fast should bulk operations be?**  
A: 2,000-10,000 records/second is typical for SQLite on SSD.

**Q: What's the maximum records I can insert?**  
A: Limited by memory and disk space. 100K+ is achievable.

**Q: Why is "No Tracking" faster?**  
A: It skips change tracking overhead, making read-only queries 2-3x faster.

**Q: Can I use a different database?**  
A: Yes! Modify `AppDbContext` to use SQL Server, PostgreSQL, etc.

**Q: Does this work on Linux/Mac?**  
A: WinUI is Windows-only, but EF Core logic is cross-platform.

---

**🎉 You're ready to explore Entity Framework Core!**

Start with the Dashboard and explore each feature at your own pace.
