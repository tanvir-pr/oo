using System.ComponentModel.DataAnnotations;

namespace HasanTanvirASP2H.Models;

public class Museum
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(5, MinimumLength = 5)]
    public string MuseumCode { get; set; } = string.Empty;

    public ICollection<Exhibition> Exhibitions { get; set; } = new List<Exhibition>();
}
