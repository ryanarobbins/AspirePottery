using AspirePottery.ApiService.Data.Models;

namespace AspirePottery.ApiService.Data;

public static class DbSeeder
{
    public static void Seed(PotteryDbContext db)
    {
        if (db.PotteryItems.Any()) return;

        var items = new List<PotteryItem>
        {
            new() { Name = "Tall Vase #1",      ClayType = "Stoneware",   Status = PotteryStatus.Complete,  ArtistName = "Maya Chen",   Notes = "Celadon glaze" },
            new() { Name = "Bowl Set A",         ClayType = "Earthenware", Status = PotteryStatus.Glazed,    ArtistName = "James Rivera" },
            new() { Name = "Mug — Morning Blue", ClayType = "Porcelain",   Status = PotteryStatus.Bisque,    ArtistName = "Sara Kim",    Notes = "Awaiting second firing" },
            new() { Name = "Teapot #3",          ClayType = "Stoneware",   Status = PotteryStatus.Greenware, ArtistName = "Maya Chen" },
            new() { Name = "Serving Platter",    ClayType = "Earthenware", Status = PotteryStatus.Fired,     ArtistName = "Tom Walsh",   Notes = "Terracotta red" },
        };

        db.PotteryItems.AddRange(items);
        db.SaveChanges();

        db.KilnFirings.AddRange(
            new KilnFiring
            {
                FiringDate = DateTime.UtcNow.AddDays(-7),
                TemperatureFahrenheit = 1940,
                FiringType = "Bisque",
                Notes = "Standard bisque cycle, cone 06",
                KilnFiringItems =
                [
                    new KilnFiringItem { PotteryItem = items[0] },
                    new KilnFiringItem { PotteryItem = items[1] },
                ]
            },
            new KilnFiring
            {
                FiringDate = DateTime.UtcNow.AddDays(-2),
                TemperatureFahrenheit = 2300,
                FiringType = "Glaze",
                Notes = "High-fire glaze, cone 10",
                KilnFiringItems =
                [
                    new KilnFiringItem { PotteryItem = items[0] },
                ]
            }
        );

        db.SaveChanges();
    }
}
