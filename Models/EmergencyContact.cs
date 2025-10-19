namespace Parcial_2.Models
{
    public class EmergencyContact
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
    }
}
