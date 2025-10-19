using Microsoft.Maui.ApplicationModel.Communication;
using Parcial_2.Models;
using Parcial_2.Services;

namespace Parcial_2;

public partial class EmergencyContactsPage : ContentPage
{
    List<EmergencyContact> _items = new();

    public EmergencyContactsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    async Task LoadAsync()
    {
        _items = await EmergencyContactsStore.GetAllAsync();
        ListView.ItemsSource = _items;
        HeaderLabel.Text = $"Contactos: {_items.Count} / {EmergencyContactsStore.MaxContacts}";
    }

    async void OnNewClicked(object sender, EventArgs e)
    {
        if (_items.Count >= EmergencyContactsStore.MaxContacts)
        {
            await DisplayAlert("Límite", "Ya alcanzaste el máximo de 8 contactos.", "OK");
            return;
        }
        await Navigation.PushAsync(new EmergencyContactEditPage(null, OnSaved));
    }

    async Task OnSaved()
    {
        await LoadAsync();
    }

    async void OnEditClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is EmergencyContact c)
        {
            await Navigation.PushAsync(new EmergencyContactEditPage(c, OnSaved));
        }
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is EmergencyContact c)
        {
            var ok = await DisplayAlert("Borrar", $"¿Eliminar {c.Name} ({c.Phone})?", "Sí", "No");
            if (!ok) return;
            await EmergencyContactsStore.RemoveAsync(c.Id);
            await LoadAsync();
        }
    }

    async void OnCallClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is EmergencyContact c)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(c.Phone))
                {
                    await DisplayAlert("Número vacío", "Este contacto no tiene número válido.", "OK");
                    return;
                }
                PhoneDialer.Open(c.Phone);
            }
            catch (FeatureNotSupportedException)
            {
                await DisplayAlert("No soportado", "Llamadas no soportadas en este dispositivo.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo abrir el marcador.\n{ex.Message}", "OK");
            }
        }
    }
}
