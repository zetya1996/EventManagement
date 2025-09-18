using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models.DTOs
{
    public class EventDTO
    {
        public int Id { get; set; }
        [Required]
        public required string Name { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Maximum length is 100")]
        public required string Location { get; set; }
        public string? Country { get; set; }
        [Range(1,uint.MaxValue)]
        public uint? Capacity { get; set; }
    }
}
