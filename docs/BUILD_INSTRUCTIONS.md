# Building and Running the Application on Windows

This guide walks you through building and running the Entity Framework Core Playground on Windows.

## Prerequisites

### Required Software
1. **Windows 10** version 1809 (Build 17763) or later
   - **Windows 11** is recommended for best experience

2. **Visual Studio 2022** (version 17.13 or later)
   - Download from: https://visualstudio.microsoft.com/downloads/
   - Choose either Community (free), Professional, or Enterprise edition

3. **Required Visual Studio Workloads**:
   - **.NET Desktop Development**
   - **Windows application development** (for WinUI 3)
   
   To install workloads:
   - Open Visual Studio Installer
   - Click "Modify" on your VS 2022 installation
   - Select the workloads mentioned above
   - Click "Modify" to install

4. **Windows 10/11 SDK**
   - Version 10.0.19041.0 or later
   - Usually installed with Visual Studio workloads

5. **.NET 10.0 SDK**
   - Download from: https://dotnet.microsoft.com/download/dotnet/10.0
   - Verify installation: Open Command Prompt and run `dotnet --version`

## Step-by-Step Build Instructions

### Option 1: Using Visual Studio (Recommended)

1. **Clone the Repository**
   ```powershell
   git clone https://github.com/sanjeipranav-sk-17890/Entity_FrameworkPOC.git
   cd Entity_FrameworkPOC
   ```

2. **Open the Solution**
   - Double-click `EFCorePlayground.sln`
   - Or: Open Visual Studio → File → Open → Project/Solution → Select `EFCorePlayground.sln`

3. **Restore NuGet Packages**
   - Visual Studio should automatically restore packages
   - If not: Right-click solution → Restore NuGet Packages
   - Or: Tools → NuGet Package Manager → Package Manager Console → Run `dotnet restore`

4. **Select Build Configuration**
   - At the top toolbar, select **Release** (or Debug for development)
   - Select **x64** platform (or ARM64 if on ARM device)

5. **Build the Solution**
   - Press **Ctrl+Shift+B**
   - Or: Build → Build Solution
   - Wait for build to complete (should take 30-60 seconds first time)

6. **Run the Application**
   - Press **F5** (with debugging)
   - Or **Ctrl+F5** (without debugging)
   - Or: Debug → Start Debugging

### Option 2: Using Command Line

1. **Clone the Repository**
   ```powershell
   git clone https://github.com/sanjeipranav-sk-17890/Entity_FrameworkPOC.git
   cd Entity_FrameworkPOC
   ```

2. **Restore Dependencies**
   ```powershell
   dotnet restore EFCorePlayground.sln
   ```

3. **Build the Project**
   ```powershell
   # For Debug build
   dotnet build EFCorePlayground.sln --configuration Debug
   
   # For Release build
   dotnet build EFCorePlayground.sln --configuration Release
   ```

4. **Run the Application**
   ```powershell
   dotnet run --project src/EFCorePlayground/EFCorePlayground.csproj
   ```

## Publishing the Application

### Create a Standalone Executable

1. **Using Visual Studio**
   - Right-click project → Publish
   - Select "Folder" as target
   - Choose output folder
   - Click "Publish"

2. **Using Command Line**
   ```powershell
   # Self-contained deployment (includes .NET runtime)
   dotnet publish src/EFCorePlayground/EFCorePlayground.csproj `
       -c Release `
       -r win-x64 `
       --self-contained true `
       -o publish/win-x64
   
   # Framework-dependent deployment (requires .NET installed)
   dotnet publish src/EFCorePlayground/EFCorePlayground.csproj `
       -c Release `
       -r win-x64 `
       --self-contained false `
       -o publish/win-x64-framework
   ```

3. **Published Files Location**
   - Files will be in the output folder you specified
   - Run `EFCorePlayground.exe` to start the application

### Publishing with AOT Compilation (Optional)

For maximum performance:

```powershell
dotnet publish src/EFCorePlayground/EFCorePlayground.csproj `
    -c Release `
    -r win-x64 `
    /p:PublishAot=true `
    -o publish/win-x64-aot
```

**Note**: AOT compilation takes longer but produces faster-starting executables.

## Troubleshooting

### Build Errors

**Error: "Windows SDK not found"**
- **Solution**: Install Windows 10/11 SDK via Visual Studio Installer
- Go to: Individual Components → SDKs, libraries, and frameworks

**Error: "Target framework not found"**
- **Solution**: Install .NET 10.0 SDK from https://dotnet.microsoft.com/download

**Error: "NuGet package restore failed"**
- **Solution**: 
  ```powershell
  dotnet nuget locals all --clear
  dotnet restore EFCorePlayground.sln --force
  ```

**Error: "XAML compilation failed"**
- **Solution**: Ensure Windows App SDK is properly installed
- Clean and rebuild: Build → Clean Solution, then Build → Rebuild Solution

### Runtime Errors

**Error: "Database cannot be opened"**
- **Solution**: Database file might be locked
  - Close all instances of the application
  - Delete the database file at: `%LOCALAPPDATA%\EFCorePlayground\efcore_playground.db`
  - Restart the application (it will recreate the database)

**Error: "Could not load assembly"**
- **Solution**: Make sure you're running on Windows 10/11
- Ensure .NET 10.0 Runtime is installed

**Application doesn't start**
- Check Windows Event Viewer for errors:
  - Windows Logs → Application
  - Look for errors from "EFCorePlayground"

### Performance Issues

**Slow startup**
- First startup initializes the database (normal)
- Consider using AOT compilation for faster startup
- Ensure antivirus isn't scanning the application

**Database operations slow**
- Check if database file is on a slow drive
- Move database to SSD for better performance
- See performance tips in README

## Verifying the Build

After successful build, verify:

1. **Output Directory**
   ```
   src/EFCorePlayground/bin/Release/net10.0-windows10.0.22621.0/x64/
   ```
   Should contain:
   - EFCorePlayground.exe
   - EFCorePlayground.dll
   - Various dependency DLLs

2. **Run Basic Test**
   - Launch the application
   - Click "Initialize DB" button
   - Navigate to "Dashboard" - should show system info
   - Navigate to "CRUD Operations" - should load customers

3. **Check Database**
   - Database should be created at:
     ```
     %LOCALAPPDATA%\EFCorePlayground\efcore_playground.db
     ```
   - Open with SQLite browser to verify tables

## Development Setup

For development and debugging:

1. **Set Startup Project**
   - Right-click `EFCorePlayground` project
   - Select "Set as Startup Project"

2. **Configure Debugging**
   - Project Properties → Debug → Select "EFCorePlayground"
   - Enable native debugging if needed

3. **Hot Reload**
   - Use **Alt+F10** or click Hot Reload button
   - Changes to C# code will reload without restart
   - XAML changes reload automatically

4. **Database Development**
   ```powershell
   # Install EF Core tools
   dotnet tool install --global dotnet-ef
   
   # Create migration
   dotnet ef migrations add MigrationName --project src/EFCorePlayground
   
   # Update database
   dotnet ef database update --project src/EFCorePlayground
   ```

## Performance Tips

1. **Build in Release Mode**: Always use Release for performance testing
2. **Close other apps**: Free up system resources
3. **Use SSD**: Place database on solid-state drive
4. **Disable debugging**: Run without debugger (Ctrl+F5)
5. **AOT Compilation**: Enable for production deployments

## Next Steps

After successful build:
1. Explore the Dashboard to see feature overview
2. Try CRUD operations with customers
3. Test bulk operations with 1,000+ records
4. Compare performance metrics
5. Review the comprehensive README for detailed usage

## Getting Help

If you encounter issues:
1. Check this troubleshooting guide
2. Review the main README.md
3. Check GitHub Issues: https://github.com/sanjeipranav-sk-17890/Entity_FrameworkPOC/issues
4. Ensure all prerequisites are installed correctly

## System Requirements Summary

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| OS | Windows 10 (1809) | Windows 11 |
| CPU | Dual-core 1.8 GHz | Quad-core 2.5 GHz+ |
| RAM | 4 GB | 8 GB+ |
| Storage | 2 GB free | SSD with 5 GB free |
| Display | 1280x720 | 1920x1080+ |
| .NET | 10.0 SDK | 10.0 SDK (latest) |

Happy coding with Entity Framework Core!