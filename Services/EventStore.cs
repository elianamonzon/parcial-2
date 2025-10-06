using System.Text.Json;
using Parcial_2.Models;

namespace Parcial_2.Services
{
    public static class EventStore
    {
        static readonly string FilePath = Path.Combine(FileSystem.AppDataDirectory, "eventos.json");
        static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };

        public static async Task<List<Evento>> LoadAsync()
        {
            if (!File.Exists(FilePath)) return new List<Evento>();
            var json = await File.ReadAllTextAsync(FilePath);
            return JsonSerializer.Deserialize<List<Evento>>(json) ?? new List<Evento>();
        }

        public static async Task SaveAsync(IEnumerable<Evento> eventos)
        {
            var json = JsonSerializer.Serialize(eventos, Opts);
            await File.WriteAllTextAsync(FilePath, json);
        }
    }
}