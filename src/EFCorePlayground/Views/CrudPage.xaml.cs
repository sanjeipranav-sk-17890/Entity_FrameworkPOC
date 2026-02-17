using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using EFCorePlayground.Services;
using EFCorePlayground.Models;
using System;
using System.Linq;

namespace EFCorePlayground.Views;

public sealed partial class CrudPage : Page
{
    private EFCoreService? _efCoreService;
    private MetricsService? _metricsService;

    public CrudPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        
        if (e.Parameter is object[] parameters && parameters.Length >= 2)
        {
            _efCoreService = parameters[0] as EFCoreService;
            _metricsService = parameters[1] as MetricsService;
        }

        _ = LoadCustomersAsync();
    }

    private async System.Threading.Tasks.Task LoadCustomersAsync()
    {
        if (_efCoreService == null) return;

        try
        {
            var (customers, executionTime) = await _efCoreService.GetAllCustomersAsync();
            CustomersListView.ItemsSource = customers;
            StatusText.Text = $"Loaded {customers.Count} customers in {executionTime}ms";
            UpdateMetrics();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private async void LoadCustomers_Click(object sender, RoutedEventArgs e)
    {
        await LoadCustomersAsync();
    }

    private async void CreateCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;

        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            ShowMessage("Please enter a customer name");
            return;
        }

        try
        {
            var customer = new Customer
            {
                Name = NameTextBox.Text,
                Email = EmailTextBox.Text,
                Phone = PhoneTextBox.Text,
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            var result = await _efCoreService.CreateCustomerAsync(customer);
            StatusText.Text = result.Message;
            UpdateMetrics();

            if (result.Success)
            {
                ClearFormFields();
                await LoadCustomersAsync();
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private async void UpdateCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null || CustomersListView.SelectedItem == null) return;

        var customer = (Customer)CustomersListView.SelectedItem;
        customer.Name = NameTextBox.Text;
        customer.Email = EmailTextBox.Text;
        customer.Phone = PhoneTextBox.Text;

        try
        {
            var result = await _efCoreService.UpdateCustomerAsync(customer);
            StatusText.Text = result.Message;
            UpdateMetrics();

            if (result.Success)
            {
                await LoadCustomersAsync();
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private async void DeleteCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null || CustomersListView.SelectedItem == null) return;

        var customer = (Customer)CustomersListView.SelectedItem;

        var dialog = new ContentDialog
        {
            Title = "Confirm Delete",
            Content = $"Are you sure you want to delete {customer.Name}?",
            PrimaryButtonText = "Delete",
            CloseButtonText = "Cancel",
            XamlRoot = this.XamlRoot
        };

        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary)
        {
            try
            {
                var deleteResult = await _efCoreService.DeleteCustomerAsync(customer.Id);
                StatusText.Text = deleteResult.Message;
                UpdateMetrics();

                if (deleteResult.Success)
                {
                    ClearFormFields();
                    await LoadCustomersAsync();
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error: {ex.Message}";
            }
        }
    }

    private void ClearForm_Click(object sender, RoutedEventArgs e)
    {
        ClearFormFields();
        CustomersListView.SelectedItem = null;
    }

    private void ClearFormFields()
    {
        NameTextBox.Text = string.Empty;
        EmailTextBox.Text = string.Empty;
        PhoneTextBox.Text = string.Empty;
    }

    private void UpdateMetrics()
    {
        if (_metricsService == null) return;

        var lastMetric = _metricsService.GetLastMetric();
        if (lastMetric != null)
        {
            ExecutionTimeText.Text = $"Execution Time: {lastMetric.ExecutionTimeMs}ms";
            RecordsAffectedText.Text = $"Records Affected: {lastMetric.RecordsAffected}";
            MemoryUsedText.Text = $"Memory Used: {lastMetric.MemoryUsedBytes / 1024:N0} KB";
        }
    }

    private void ShowMessage(string message)
    {
        StatusText.Text = message;
    }
}
