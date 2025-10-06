using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Parcial_2.Models;
using Parcial_2.Services;

namespace Parcial_2.ViewModels
{
    public class DiaCalendario : INotifyPropertyChanged
    {
        public DateTime Fecha { get; set; }
        public bool EsDelMesActual { get; set; }

        bool _tieneEvento;
        public bool TieneEvento
        {
            get => _tieneEvento;
            set { _tieneEvento = value; OnPropertyChanged(); }
        }

        public string Texto => Fecha.Day.ToString();

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public class CalendarioViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<DiaCalendario> Dias { get; } = new();
        public ObservableCollection<Evento> Eventos { get; } = new();

        DateTime _mesActual = new(DateTime.Now.Year, DateTime.Now.Month, 1);
        public DateTime MesActual
        {
            get => _mesActual;
            set { _mesActual = value; OnPropertyChanged(); RefrescarMes(); }
        }

        public string TituloMes => MesActual.ToString("MMMM yyyy");

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        public async Task CargarAsync()
        {
            Eventos.Clear();
            foreach (var e in await EventStore.LoadAsync())
                Eventos.Add(e);
            RefrescarMes();
        }

        public void RefrescarMes()
        {
            Dias.Clear();

            var primerDia = new DateTime(MesActual.Year, MesActual.Month, 1);
            int offset = ((int)primerDia.DayOfWeek + 6) % 7; // Lunes=0
            var inicio = primerDia.AddDays(-offset);

            for (int i = 0; i < 42; i++)
            {
                var fecha = inicio.AddDays(i);
                Dias.Add(new DiaCalendario
                {
                    Fecha = fecha,
                    EsDelMesActual = fecha.Month == MesActual.Month,
                    TieneEvento = Eventos.Any(ev => ev.FechaHora.Date == fecha.Date)
                });
            }

            OnPropertyChanged(nameof(Dias));
            OnPropertyChanged(nameof(TituloMes));
        }

        public async Task AgregarEventoAsync(Evento e)
        {
            Eventos.Add(e);
            await EventStore.SaveAsync(Eventos);

            var celda = Dias.FirstOrDefault(d => d.Fecha.Date == e.FechaHora.Date);
            if (celda != null) celda.TieneEvento = true;

            await NotificationService.ProgramarRecordatoriosAsync(e);
        }

        public void MesAnterior() => MesActual = MesActual.AddMonths(-1);
        public void MesSiguiente() => MesActual = MesActual.AddMonths(1);

        public IEnumerable<Evento> EventosDe(DateTime fecha)
        => Eventos.Where(e => e.FechaHora.Date == fecha.Date)
              .OrderBy(e => e.FechaHora);

        public IEnumerable<Evento> EventosPendientes()
            => Eventos.Where(e => e.FechaHora >= DateTime.Now)
                      .OrderBy(e => e.FechaHora);

    }
}