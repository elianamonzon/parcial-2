using Parcial_2.Services;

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
    }

    private async void OnEmergencyCallClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EmergencyContactsPage());
    }

    private async void OnOpenNotesClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Notas", "Aquí más adelante haremos las notas rápidas 📝", "OK");
    }

    // 🔔 Nuevo método para el botón de Alarmas
    private async void OnOpenAlarmsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AlarmsPage());
    }
}
