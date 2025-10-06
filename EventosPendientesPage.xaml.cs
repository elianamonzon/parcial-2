using Parcial_2.ViewModels;

namespace Parcial_2;

public partial class EventosPendientesPage : ContentPage
{
    readonly CalendarioViewModel _vm;

    public EventosPendientesPage(CalendarioViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Lista.ItemsSource = _vm.EventosPendientes();
    }
}
