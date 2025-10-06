using Parcial_2.Models;

namespace Parcial_2;

public partial class AddEventPage : ContentPage
{
    readonly DateTime _fechaSeleccionada;
    readonly Func<Evento, Task> _onSave;

    public AddEventPage(DateTime fechaSeleccionada, Func<Evento, Task> onSave)
    {
        InitializeComponent();
        _fechaSeleccionada = fechaSeleccionada;
        _onSave = onSave;

        FechaPicker.Date = _fechaSeleccionada.Date;
        HoraPicker.Time = new TimeSpan(9, 0, 0);
    }

    async void OnGuardarClicked(object sender, EventArgs e)
    {
        var fecha = FechaPicker.Date;
        var hora = HoraPicker.Time;
        var nota = NotaEditor.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nota))
        {
            await DisplayAlert("Falta la nota", "Escribí algo para recordar.", "OK");
            return;
        }

        var ev = new Evento { FechaHora = fecha.Date + hora, Nota = nota };
        await _onSave(ev);
        await Navigation.PopAsync();
    }

    async void OnCancelarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
