using System.Text.Json;
using Parcial_2.Models;

namespace Parcial_2.Services
{
    public static class EmergencyContactsStore
    {
        static readonly string FilePath = Path.Combine(FileSystem.AppDataDirectory, "emergency_contacts.json");
        static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };
        public const int MaxContacts = 8;

        public static async Task<List<EmergencyContact>> GetAllAsync()
        {
            if (!File.Exists(FilePath)) return new();
            var json = await File.ReadAllTextAsync(FilePath);
            return JsonSerializer.Deserialize<List<EmergencyContact>>(json) ?? new();
        }

        static async Task SaveAllAsync(List<EmergencyContact> items)
        {
            var json = JsonSerializer.Serialize(items, Opts);
            await File.WriteAllTextAsync(FilePath, json);
        }

        public static async Task<bool> AddAsync(EmergencyContact c)
        {
            var list = await GetAllAsync();
            if (list.Count >= MaxContacts) return false;
            c.Phone = new string((c.Phone ?? "").Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(c.Id)) c.Id = Guid.NewGuid().ToString("N");
            list.Add(c);
            await SaveAllAsync(list);
            return true;
        }

        public static async Task UpdateAsync(EmergencyContact c)
        {
            var list = await GetAllAsync();
            var idx = list.FindIndex(x => x.Id == c.Id);
            if (idx >= 0)
            {
                c.Phone = new string((c.Phone ?? "").Where(char.IsDigit).ToArray());
                list[idx] = c;
                await SaveAllAsync(list);
            }
        }

        public static async Task RemoveAsync(string id)
        {
            var list = await GetAllAsync();
            list.RemoveAll(x => x.Id == id);
            await SaveAllAsync(list);
        }

        public static async Task ClearAsync() => await SaveAllAsync(new());
    }
}
