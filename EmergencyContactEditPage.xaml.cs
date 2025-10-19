using Parcial_2.Models;
using Parcial_2.Services;

namespace Parcial_2;

public partial class EmergencyContactEditPage : ContentPage
{
    EmergencyContact _model;
    readonly Func<Task> _onSaved;

    public EmergencyContactEditPage(EmergencyContact? contact, Func<Task> onSaved)
    {
        InitializeComponent();
        _onSaved = onSaved;

        _model = contact != null
            ? new EmergencyContact { Id = contact.Id, Name = contact.Name, Phone = contact.Phone }
            : new EmergencyContact();

        NameEntry.Text = _model.Name;
        PhoneEntry.Text = _model.Phone;
    }

    async void OnSaveClicked(object sender, EventArgs e)
    {
        _model.Name = (NameEntry.Text ?? "").Trim();
        _model.Phone = new string((PhoneEntry.Text ?? "").Where(char.IsDigit).ToArray());

        if (string.IsNullOrWhiteSpace(_model.Name) || string.IsNullOrWhiteSpace(_model.Phone))
        {
            await DisplayAlert("Faltan datos", "Completá nombre y número.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(_model.Id))
            _model.Id = Guid.NewGuid().ToString("N");

        // Si existe, actualizo; si no, agrego (respetando el tope)
        var all = await EmergencyContactsStore.GetAllAsync();
        if (all.Any(c => c.Id == _model.Id))
        {
            await EmergencyContactsStore.UpdateAsync(_model);
        }
        else
        {
            var ok = await EmergencyContactsStore.AddAsync(_model);
            if (!ok)
            {
                await DisplayAlert("Límite", "Máximo 8 contactos. Borrá uno para agregar otro.", "OK");
                return;
            }
        }

        await _onSaved();
        await Navigation.PopAsync();
    }

    async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
