namespace Parcial_2;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnOpenGroceryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GroceryListsPage());
    }


    private async void OnOpenCalendarClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CalendarPage()); // abrir calendario
        // await DisplayAlert("Calendario", "Aquí más adelante haremos el calendario 📅", "OK");
    }

    private async void OnOpenContactsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Contactos", "Aquí más adelante haremos los contactos de emergencia 📞", "OK");
    }

    private async void OnOpenNotesClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notas", "Aquí más adelante haremos las notas rápidas 📝", "OK");
    }
}
