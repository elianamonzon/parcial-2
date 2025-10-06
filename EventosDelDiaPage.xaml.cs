using Parcial_2.Models;
using Parcial_2.ViewModels;

namespace Parcial_2;

public partial class EventosDelDiaPage : ContentPage
{
    readonly CalendarioViewModel _vm;
    readonly DateTime _fecha;

    public EventosDelDiaPage(CalendarioViewModel vm, DateTime fecha)
    {
        InitializeComponent();
        _vm = vm;
        _fecha = fecha.Date;
        FechaLabel.Text = _fecha.ToString("dddd dd/MM/yyyy").ToUpperInvariant();
        RefrescarLista();
    }

    void RefrescarLista()
    {
        Lista.ItemsSource = _vm.EventosDe(_fecha);
    }

    async void OnAgregarOtroClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddEventPage(_fecha, async (Evento ev) =>
        {
            await _vm.AgregarEventoAsync(ev);
            RefrescarLista(); // vuelve y refresca la lista
        }));
    }
}
