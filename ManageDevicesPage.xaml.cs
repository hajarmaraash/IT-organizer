using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ITDutiesOrganizer;

public partial class ManageDevicesPage : ContentPage
{
    private readonly ObservableCollection<DeviceInfo> devices = new();

    public ManageDevicesPage()
    {
        InitializeComponent();

        // Adding some sample data for your medical center setup
        devices.Add(new DeviceInfo { Name = "Main Reception Printer", Type = "Printer", Status = "Active" });
        devices.Add(new DeviceInfo { Name = "Informatics Server 01", Type = "Server", Status = "Active" });

        devicesList.ItemsSource = devices;
    }

    private async void OnAddDeviceClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(deviceNameEntry.Text) || string.IsNullOrWhiteSpace(deviceTypeEntry.Text))
        {
            await DisplayAlert("Missing Info", "Please enter both Name and Type.", "OK");
            return;
        }

        devices.Add(new DeviceInfo
        {
            Name = deviceNameEntry.Text.Trim(),
            Type = deviceTypeEntry.Text.Trim(),
            Status = "Active"
        });

        deviceNameEntry.Text = string.Empty;
        deviceTypeEntry.Text = string.Empty;
    }

    private void OnStatusToggleClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is DeviceInfo device)
        {
            // Toggle status
            device.Status = (device.Status == "Active") ? "In Repair" : "Active";
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

public class DeviceInfo : INotifyPropertyChanged
{
    private string name = string.Empty;
    private string type = string.Empty;
    private string status = "Active";

    public string Name { get => name; set { name = value; OnPropertyChanged(); } }
    public string Type { get => type; set { type = value; OnPropertyChanged(); } }
    public string Status
    {
        get => status;
        set { status = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusColor)); }
    }

    // Green for working, Red for items that need your attention
    public Color StatusColor => Status == "Active" ? Colors.Green : Colors.Red;

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}