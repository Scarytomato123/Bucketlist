using BucketlistAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<UserState>();

var connectionString = "Server=localhost;Database=BucketListDB;User=root;Password=1234;";
builder.Services.AddDbContext<BucketListDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));



// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//here comes our get/set/post/...
// GET: Alle bucket list items van een user (met executed status)
app.MapGet("/users/{userId}/bucketlist", async (int userId, BucketListDbContext db) =>
{
    var items = await db.Personalbucketlists
        .Where(pbl => pbl.FkUser == userId)
        .Include(pbl => pbl.FkBucketListItemNavigation)
        .Select(pbl => new
        {
            ItemId = pbl.FkBucketListItem,
            Name = pbl.FkBucketListItemNavigation.NameBucketListItem,
            Description = pbl.FkBucketListItemNavigation.DescriptionBucketListItem,
            Executed = pbl.Executed
        })
        .ToListAsync();

    return Results.Ok(items);
});

// POST: Voeg een item toe aan de bucket list van een user
app.MapPost("/users/{userId}/bucketlist/{itemId}", async (int userId, int itemId, BucketListDbContext db) =>
{
    // Check of item al bestaat voor deze user
    var exists = await db.Personalbucketlists
        .AnyAsync(pbl => pbl.FkUser == userId && pbl.FkBucketListItem == itemId);

    if (exists)
        return Results.Conflict("Item already in bucket list");

    var personalItem = new Personalbucketlist
    {
        FkUser = userId,
        FkBucketListItem = itemId,
        Executed = false
    };

    db.Personalbucketlists.Add(personalItem);
    await db.SaveChangesAsync();

    return Results.Created($"/users/{userId}/bucketlist", personalItem);
});

// PUT: Markeer een item als executed/not executed
app.MapPut("/users/{userId}/bucketlist/{itemId}/toggle", async (int userId, int itemId, BucketListDbContext db) =>
{
    var item = await db.Personalbucketlists
        .FirstOrDefaultAsync(pbl => pbl.FkUser == userId && pbl.FkBucketListItem == itemId);

    if (item == null)
        return Results.NotFound();

    item.Executed = !item.Executed; // Toggle
    await db.SaveChangesAsync();

    return Results.Ok(new { Executed = item.Executed });
});

// DELETE: Verwijder een item uit de bucket list van een user
app.MapDelete("/users/{userId}/bucketlist/{itemId}", async (int userId, int itemId, BucketListDbContext db) =>
{
    var item = await db.Personalbucketlists
        .FirstOrDefaultAsync(pbl => pbl.FkUser == userId && pbl.FkBucketListItem == itemId);

    if (item == null)
        return Results.NotFound();

    db.Personalbucketlists.Remove(item);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

// GET: Alle beschikbare bucket list items
app.MapGet("/bucketlistitems", async (BucketListDbContext db) =>
{
    var items = await db.Personalbucketlists.ToListAsync();
    return Results.Ok(items);
});

// GET: Geef lijst alle activiteiten
app.MapGet("/emmerlijst", async (BucketListDbContext db) =>
{
    var items = await db.Bucketlistitems
            .Select(item => new
            {
                Id = item.IdBucketListItem,
                Name = item.NameBucketListItem,
                Description = item.DescriptionBucketListItem
            })
            .ToListAsync();

    return Results.Ok(items);
});

//GET: kijk als wachtwoord en username overeenkomen en link met id
app.MapGet("/login", async (string username, string password, BucketListDbContext db) =>
{
    var user = await db.Users
        .Where(u => u.NameUser == username && u.PassWordUser == password)
        .Select(u => new { IdUser = u.IdUser, NameUser = u.NameUser })
        .FirstOrDefaultAsync();

    if (user == null)
        return Results.Unauthorized();

    return Results.Ok(user);
});


// POST: Voeg een item toe aan de bucket list items met naam en beschrijving
app.MapPost("/addbucketlistitems", async (string bucketListItemName, string bucketListItemDescription, BucketListDbContext db) =>
{
    // Check of een item met dezelfde naam al bestaat
    var exists = await db.Bucketlistitems
        .AnyAsync(item => item.NameBucketListItem == bucketListItemName);

    if (exists)
        return Results.Conflict("Da besta al");

    // Maak een nieuw bucketlistitem aan
    var newBucketListItem = new Bucketlistitem
    {
        NameBucketListItem = bucketListItemName,
        DescriptionBucketListItem = bucketListItemDescription
    };

    db.Bucketlistitems.Add(newBucketListItem);
    await db.SaveChangesAsync();

    return Results.Created($"/bucketlistitems/{newBucketListItem.IdBucketListItem}", newBucketListItem);
});

//Post: maak een ACC aan
app.MapPost("/users/register", async (string username, string password, BucketListDbContext db) =>
{
    var exists = await db.Users
    .AnyAsync(pbl => pbl.NameUser == username);
    if (exists)
        return Results.Conflict("Acount already in bucket list");
    //zet in databank
    var User = new User { NameUser = username, PassWordUser = password };

    db.Users.Add(User);
    await db.SaveChangesAsync();


    return Results.Created($"/users/register", User);
});

//Get: krijg naam aan als je id geeft
app.MapGet("getUserName", async (string userId, BucketListDbContext db) =>
{
    var user = await db.Personalbucketlists
    
    .ToListAsync();

    return Results.Ok();
});


app.Run();