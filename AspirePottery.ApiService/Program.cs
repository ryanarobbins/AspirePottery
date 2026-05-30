using AspirePottery.ApiService.Data;
using AspirePottery.ApiService.Data.Models;
using AspirePottery.ApiService.Sms;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<PotteryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("pottery-db")
        ?? "Data Source=pottery.db"));

if (builder.Configuration["Sms:AccountSid"] is not null)
    builder.Services.AddSingleton<ISmsService, TwilioSmsService>();
else
    builder.Services.AddSingleton<ISmsService, ConsoleSmsService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

// Migrate and seed on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PotteryDbContext>();
    db.Database.Migrate();
    DbSeeder.Seed(db);
}

// ---------------------------------------------------------------------------
// Pottery endpoints
// ---------------------------------------------------------------------------

app.MapGet("/pottery", async (PotteryDbContext db) =>
    await db.PotteryItems.OrderBy(p => p.CreatedAt).ToListAsync());

app.MapGet("/pottery/{id:int}", async (int id, PotteryDbContext db) =>
    await db.PotteryItems.FindAsync(id) is PotteryItem item
        ? Results.Ok(item)
        : Results.NotFound());

app.MapPost("/pottery", async (PotteryItem item, PotteryDbContext db) =>
{
    item.CreatedAt = DateTime.UtcNow;
    db.PotteryItems.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/pottery/{item.Id}", item);
});

app.MapPut("/pottery/{id:int}", async (int id, PotteryItem updated, PotteryDbContext db, ISmsService sms) =>
{
    var item = await db.PotteryItems.FindAsync(id);
    if (item is null) return Results.NotFound();

    var previousStatus = item.Status;

    item.Name         = updated.Name;
    item.ClayType     = updated.ClayType;
    item.Status       = updated.Status;
    item.ArtistName   = updated.ArtistName;
    item.ContactPhone = updated.ContactPhone;
    item.Notes        = updated.Notes;

    await db.SaveChangesAsync();

    // Send SMS only on the Fired → ReadyForPickup transition
    if (previousStatus == PotteryStatus.Fired
        && item.Status == PotteryStatus.ReadyForPickup
        && !string.IsNullOrWhiteSpace(item.ContactPhone))
    {
        await sms.SendAsync(
            item.ContactPhone,
            $"Hi {item.ArtistName}! Your piece \"{item.Name}\" is out of the kiln " +
            $"and ready to pick up at Clay & Fire Studio.");
    }

    return Results.Ok(item);
});

app.MapDelete("/pottery/{id:int}", async (int id, PotteryDbContext db) =>
{
    var item = await db.PotteryItems.FindAsync(id);
    if (item is null) return Results.NotFound();
    db.PotteryItems.Remove(item);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// ---------------------------------------------------------------------------
// Kiln firing endpoints
// ---------------------------------------------------------------------------

app.MapGet("/kiln", async (PotteryDbContext db) =>
    await db.KilnFirings
        .Include(f => f.KilnFiringItems)
        .OrderByDescending(f => f.FiringDate)
        .Select(f => new
        {
            f.Id,
            f.FiringDate,
            f.TemperatureFahrenheit,
            f.FiringType,
            f.Notes,
            PieceCount = f.KilnFiringItems.Count,
            PotteryItemIds = f.KilnFiringItems.Select(kfi => kfi.PotteryItemId).ToList()
        })
        .ToListAsync());

app.MapGet("/kiln/{id:int}", async (int id, PotteryDbContext db) =>
{
    var firing = await db.KilnFirings
        .Include(f => f.KilnFiringItems)
        .FirstOrDefaultAsync(f => f.Id == id);
    return firing is null ? Results.NotFound() : Results.Ok(new
    {
        firing.Id,
        firing.FiringDate,
        firing.TemperatureFahrenheit,
        firing.FiringType,
        firing.Notes,
        PieceCount = firing.KilnFiringItems.Count,
        PotteryItemIds = firing.KilnFiringItems.Select(kfi => kfi.PotteryItemId).ToList()
    });
});

app.MapPost("/kiln", async (KilnFiringRequest request, PotteryDbContext db) =>
{
    var firing = new KilnFiring
    {
        FiringDate = request.FiringDate,
        TemperatureFahrenheit = request.TemperatureFahrenheit,
        FiringType = request.FiringType,
        Notes = request.Notes,
        KilnFiringItems = request.PotteryItemIds
            .Select(pid => new KilnFiringItem { PotteryItemId = pid })
            .ToList()
    };
    db.KilnFirings.Add(firing);
    await db.SaveChangesAsync();
    return Results.Created($"/kiln/{firing.Id}", firing.Id);
});

app.MapPut("/kiln/{id:int}", async (int id, KilnFiringRequest request, PotteryDbContext db) =>
{
    var firing = await db.KilnFirings
        .Include(f => f.KilnFiringItems)
        .FirstOrDefaultAsync(f => f.Id == id);
    if (firing is null) return Results.NotFound();

    firing.FiringDate = request.FiringDate;
    firing.TemperatureFahrenheit = request.TemperatureFahrenheit;
    firing.FiringType = request.FiringType;
    firing.Notes = request.Notes;

    db.KilnFiringItems.RemoveRange(firing.KilnFiringItems);
    firing.KilnFiringItems = request.PotteryItemIds
        .Select(pid => new KilnFiringItem { PotteryItemId = pid, KilnFiringId = id })
        .ToList();

    await db.SaveChangesAsync();
    return Results.Ok(firing.Id);
});

app.MapDelete("/kiln/{id:int}", async (int id, PotteryDbContext db) =>
{
    var firing = await db.KilnFirings
        .Include(f => f.KilnFiringItems)
        .FirstOrDefaultAsync(f => f.Id == id);
    if (firing is null) return Results.NotFound();
    db.KilnFirings.Remove(firing);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDefaultEndpoints();
app.Run();

record KilnFiringRequest(
    DateTime FiringDate,
    int TemperatureFahrenheit,
    string FiringType,
    string? Notes,
    List<int> PotteryItemIds);
