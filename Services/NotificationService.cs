using Parcial_2.Models;

#if ANDROID
using Plugin.LocalNotification;

namespace Parcial_2.Services
{
    public static class NotificationService
    {
        public static async Task ProgramarRecordatoriosAsync(Evento ev)
        {
            var t1 = ev.FechaHora.AddDays(-1);
            var t2 = ev.FechaHora.AddHours(-3);
            var ahora = DateTime.Now;
            int idBase = ev.FechaHora.GetHashCode();

            if (t1 > ahora)
            {
                var req1 = new NotificationRequest
                {
                    NotificationId = Math.Abs(idBase) + 1,
                    Title = "Recordatorio de evento",
                    Description = $"{ev.Nota} – Mañana {ev.FechaHora:HH:mm}",
                    Schedule = new NotificationRequestSchedule { NotifyTime = t1 }
                };
                await LocalNotificationCenter.Current.Show(req1);
            }

            if (t2 > ahora)
            {
                var req2 = new NotificationRequest
                {
                    NotificationId = Math.Abs(idBase) + 2,
                    Title = "Recordatorio de evento",
                    Description = $"{ev.Nota} – Hoy {ev.FechaHora:HH:mm}",
                    Schedule = new NotificationRequestSchedule { NotifyTime = t2 }
                };
                await LocalNotificationCenter.Current.Show(req2);
            }
        }
    }
}
#else
namespace Parcial_2.Services
{
    public static class NotificationService
    {
        public static Task ProgramarRecordatoriosAsync(Evento ev) => Task.CompletedTask;
    }
}
#endif
