namespace AspirePottery.ApiService.Data.Models;

public class KilnFiring
{
    public int Id { get; set; }
    public DateTime FiringDate { get; set; }
    public int TemperatureFahrenheit { get; set; }
    public required string FiringType { get; set; } // "Bisque" or "Glaze"
    public string? Notes { get; set; }

    public ICollection<KilnFiringItem> KilnFiringItems { get; set; } = [];
}

public class KilnFiringItem
{
    public int KilnFiringId { get; set; }
    public KilnFiring KilnFiring { get; set; } = null!;

    public int PotteryItemId { get; set; }
    public PotteryItem PotteryItem { get; set; } = null!;
}
