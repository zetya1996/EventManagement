using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models
{
    public class Event
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        [StringLength(100,ErrorMessage = "Maximum length is 100")]
        public required string Location { get; set; }
        public string? Country { get; set; }
        public uint? Capacity { get; set; }

        public required AppUser Owner { get;set; }
    }
}
