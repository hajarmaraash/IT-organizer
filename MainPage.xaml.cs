using Microsoft.Maui.Controls;

namespace ITDutiesOrganizer;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnDutiesClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new DutiesPage());
    }

    private async void OnIssuesClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new IssuesPage());
    }

    private async void OnManageDevicesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ManageDevicesPage());
    }
}