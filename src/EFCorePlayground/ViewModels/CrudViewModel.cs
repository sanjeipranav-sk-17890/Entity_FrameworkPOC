using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EFCorePlayground.Models;
using EFCorePlayground.Services;
using System.Collections.ObjectModel;

namespace EFCorePlayground.ViewModels;

public partial class CrudViewModel : ObservableObject
{
    private readonly EFCoreService _efCoreService;

    [ObservableProperty]
    private ObservableCollection<Customer> _customers = new();

    [ObservableProperty]
    private Customer? _selectedCustomer;

    [ObservableProperty]
    private string _newCustomerName = string.Empty;

    [ObservableProperty]
    private string _newCustomerEmail = string.Empty;

    [ObservableProperty]
    private string _newCustomerPhone = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoading = false;

    [ObservableProperty]
    private string _lastOperationTime = string.Empty;

    public CrudViewModel(EFCoreService efCoreService)
    {
        _efCoreService = efCoreService;
    }

    [RelayCommand]
    private async Task LoadCustomersAsync()
    {
        IsLoading = true;
        StatusMessage = "Loading customers...";
        
        try
        {
            var (customers, executionTime) = await _efCoreService.GetAllCustomersAsync();
            Customers.Clear();
            foreach (var customer in customers)
            {
                Customers.Add(customer);
            }
            
            LastOperationTime = $"{executionTime}ms";
            StatusMessage = $"Loaded {customers.Count} customers in {executionTime}ms";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task CreateCustomerAsync()
    {
        if (string.IsNullOrWhiteSpace(NewCustomerName))
        {
            StatusMessage = "Please enter a customer name";
            return;
        }

        IsLoading = true;
        StatusMessage = "Creating customer...";
        
        try
        {
            var customer = new Customer
            {
                Name = NewCustomerName,
                Email = NewCustomerEmail,
                Phone = NewCustomerPhone,
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            var (success, message, _, executionTime) = await _efCoreService.CreateCustomerAsync(customer);
            
            LastOperationTime = $"{executionTime}ms";
            StatusMessage = message;

            if (success)
            {
                NewCustomerName = string.Empty;
                NewCustomerEmail = string.Empty;
                NewCustomerPhone = string.Empty;
                await LoadCustomersAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task UpdateCustomerAsync()
    {
        if (SelectedCustomer == null)
        {
            StatusMessage = "Please select a customer to update";
            return;
        }

        IsLoading = true;
        StatusMessage = "Updating customer...";
        
        try
        {
            var (success, message, _, executionTime) = await _efCoreService.UpdateCustomerAsync(SelectedCustomer);
            
            LastOperationTime = $"{executionTime}ms";
            StatusMessage = message;

            if (success)
            {
                await LoadCustomersAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task DeleteCustomerAsync()
    {
        if (SelectedCustomer == null)
        {
            StatusMessage = "Please select a customer to delete";
            return;
        }

        IsLoading = true;
        StatusMessage = "Deleting customer...";
        
        try
        {
            var (success, message, _, executionTime) = await _efCoreService.DeleteCustomerAsync(SelectedCustomer.Id);
            
            LastOperationTime = $"{executionTime}ms";
            StatusMessage = message;

            if (success)
            {
                SelectedCustomer = null;
                await LoadCustomersAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
