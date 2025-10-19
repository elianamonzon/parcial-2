using System.Collections.ObjectModel;
using Microsoft.Maui.Storage;
using System.Text.Json;

#if ANDROID
using Plugin.LocalNotification;
#endif

namespace Parcial_2;

public partial class AlarmsPage : ContentPage
{
    public ObservableCollection<AlarmItem> Items { get; } = new();
    const string PrefKey = "Alarms_V1";

    public AlarmsPage()
    {
        InitializeComponent();
        LoadFromPrefs();
        AlarmsList.ItemsSource = Items;
        DatePicker.Date = DateTime.Today;
        TimePicker.Time = new TimeSpan(DateTime.Now.Hour, (DateTime.Now.Minute / 5) * 5, 0);
    }

    void LoadFromPrefs()
    {
        try
        {
            var json = Preferences.Get(PrefKey, "[]");
            var arr = JsonSerializer.Deserialize<List<AlarmItemDto>>(json) ?? new();
            Items.Clear();
            foreach (var dto in arr)
            {
                var item = AlarmItem.FromDto(dto);
                Items.Add(Wire(item));
            }
        }
        catch { /* ignorar */ }
    }

    void SaveToPrefs()
    {
        var arr = Items.Select(i => i.ToDto()).ToList();
        var json = JsonSerializer.Serialize(arr);
        Preferences.Set(PrefKey, json);
    }

    AlarmItem Wire(AlarmItem item)
    {
        item.CancelCommand = new Command(() => Cancel(item));
        return item;
    }

    async void OnScheduleClicked(object sender, EventArgs e)
    {
        var title = TitleEntry?.Text?.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlert("Falta título", "Poné un título para la alarma.", "OK");
            return;
        }

        var when = DatePicker.Date + TimePicker.Time;
        if (when <= DateTime.Now)
        {
            await DisplayAlert("Hora inválida", "La fecha/hora debe ser a futuro.", "OK");
            return;
        }

        var id = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % int.MaxValue);

#if ANDROID
        var request = new NotificationRequest
        {
            NotificationId = id,
            Title = "⏰ " + title,
            Description = $"Alarma para {when:g}",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = when,
                AllowWhileIdle = true // ✅ cambio correcto para .NET 8
            }
        };
        await LocalNotificationCenter.Current.Show(request);
    #else
        
    #endif

        var item = new AlarmItem
        {
            Id = id,
            Title = title,
            When = when
        };
        Items.Add(Wire(item));
        SaveToPrefs();
        TitleEntry.Text = string.Empty;
    }

    void Cancel(AlarmItem item)
    {
#if ANDROID
        LocalNotificationCenter.Current.Cancel(item.Id);
#endif
        Items.Remove(item);
        SaveToPrefs();
    }
}

public class AlarmItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime When { get; set; }
    public string WhenString => When.ToString("g");
    public Command? CancelCommand { get; set; }

    public AlarmItemDto ToDto() => new() { Id = Id, Title = Title, When = When };
    public static AlarmItem FromDto(AlarmItemDto dto) =>
        new() { Id = dto.Id, Title = dto.Title ?? "", When = dto.When };
}

public class AlarmItemDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public DateTime When { get; set; }
}
