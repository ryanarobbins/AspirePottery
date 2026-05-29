namespace AspirePottery.ApiService.Data.Models;

public enum PotteryStatus
{
    Greenware,
    Bisque,
    Glazed,
    Fired,
    Complete
}

public class PotteryItem
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string ClayType { get; set; }
    public PotteryStatus Status { get; set; }
    public required string ArtistName { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<KilnFiringItem> KilnFiringItems { get; set; } = [];
}
