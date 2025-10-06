using Parcial_2.ViewModels;

namespace Parcial_2;

public partial class CalendarPage : ContentPage
{
    readonly CalendarioViewModel vm = new();

    public CalendarPage()
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await vm.CargarAsync();
        MesLabel.Text = Capitalizar(vm.TituloMes);
        DiasView.ItemsSource = vm.Dias;
    }

    void OnPrevClicked(object sender, EventArgs e)
    {
        vm.MesAnterior();
        MesLabel.Text = Capitalizar(vm.TituloMes);
        DiasView.ItemsSource = vm.Dias;
    }

    void OnNextClicked(object sender, EventArgs e)
    {
        vm.MesSiguiente();
        MesLabel.Text = Capitalizar(vm.TituloMes);
        DiasView.ItemsSource = vm.Dias;
    }

    async void OnDiaTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is DiaCalendario dia)
        {
            await Navigation.PushAsync(new EventosDelDiaPage(vm, dia.Fecha));
        }
    }

    async void OnPendientesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EventosPendientesPage(vm));
    }

    static string Capitalizar(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s.Substring(1);
}
