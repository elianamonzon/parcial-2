namespace Parcial_2;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        bool done = Preferences.Get("OnboardingCompleted", false);

        if (done)
        {
            // Si ya completó la pantalla inicial, ir directo a Home
            MainPage = new NavigationPage(new HomePage());
        }
        else
        {
            // Si no, mostrar la pantalla de inicio
            MainPage = new MainPage();
        }
    }
}
