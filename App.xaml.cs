namespace ITDutiesOrganizer;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // We create the page first to ensure it's not null
        var rootPage = new NavigationPage(new MainPage());

        return new Window(rootPage)
        {
            Title = "IT Duties Organizer" // Optional: Sets the title bar text
        };
    }
}