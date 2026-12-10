namespace HasanTanvirASP2H.DTOs;

public class ExhibitionResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal TicketPrice { get; set; }
    public int DailyCapacity { get; set; }
    public int DurationMinutes { get; set; }
    public string? Description { get; set; }
    public bool IsOpen { get; set; }
    public string MuseumName { get; set; } = string.Empty;
}
