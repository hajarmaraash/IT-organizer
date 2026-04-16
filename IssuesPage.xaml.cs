using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ITDutiesOrganizer;

public partial class IssuesPage : ContentPage
{
    private readonly ObservableCollection<IssueItem> issues = new();

    public IssuesPage()
    {
        InitializeComponent();
        issuesList.ItemsSource = issues;
    }

    private async void OnAddIssueClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(issueEntry.Text))
        {
            await DisplayAlertAsync("Warning", "Please enter an issue.", "OK");
            return;
        }

        issues.Add(new IssueItem
        {
            Name = issueEntry.Text.Trim(),
            Status = "Open",
            IsFixed = false
        });

        issueEntry.Text = string.Empty;
    }

    private async void OnFixClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is IssueItem issue)
        {
            issue.IsFixed = !issue.IsFixed;
            issue.Status = issue.IsFixed ? "Fixed" : "Open";
        }
    }

    // THIS IS THE METHOD THE ERROR IS LOOKING FOR
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

public class IssueItem : INotifyPropertyChanged
{
    private string name = string.Empty;
    private string status = "Open";
    private bool isFixed;

    public string Name { get => name; set { name = value; OnPropertyChanged(); } }
    public string Status { get => status; set { status = value; OnPropertyChanged(); } }
    public bool IsFixed
    {
        get => isFixed;
        set { isFixed = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusColor)); OnPropertyChanged(nameof(ButtonText)); }
    }

    public Color StatusColor => IsFixed ? Colors.Green : Colors.Red;
    public string ButtonText => IsFixed ? "Undo" : "Mark Fixed";

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}