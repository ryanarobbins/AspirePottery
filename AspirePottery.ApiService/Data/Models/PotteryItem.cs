namespace AspirePottery.ApiService.Data.Models;

public enum PotteryStatus
{
    Greenware     = 0,
    Bisque        = 1,
    Glazed        = 2,
    Fired         = 3,  // currently in / just placed in the kiln
    ReadyForPickup = 4, // out of the kiln — artist is notified by SMS
    Complete      = 5   // artist has collected the piece
}

public class PotteryItem
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string ClayType { get; set; }
    public PotteryStatus Status { get; set; }
    public required string ArtistName { get; set; }
    public string? ContactPhone { get; set; }
    public string? PictureBlobName { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<KilnFiringItem> KilnFiringItems { get; set; } = [];
}
