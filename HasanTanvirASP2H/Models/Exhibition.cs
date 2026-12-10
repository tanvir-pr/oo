using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HasanTanvirASP2H.Models;

public class Exhibition
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(160, MinimumLength = 4)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(0, 25000)]
    public decimal TicketPrice { get; set; }

    [Required]
    [Range(1, 1000)]
    public int DailyCapacity { get; set; }

    [Required]
    [Range(15, 240)]
    public int DurationMinutes { get; set; }

    [MaxLength(750)]
    public string? Description { get; set; }

    public bool IsOpen { get; set; }

    [ForeignKey(nameof(Museum))]
    public int MuseumId { get; set; }

    public Museum? Museum { get; set; }
}
