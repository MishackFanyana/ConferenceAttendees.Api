using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var mongoConn = builder.Configuration["Mongo:ConnectionString"]
    ?? "mongodb://admin:mishack1982@mongo-service:27017/ConferenceDB?authSource=admin";
var mongoDbName = builder.Configuration["Mongo:DatabaseName"] ?? "ConferenceDB";

var mongoClient = new MongoClient(mongoConn);
var database = mongoClient.GetDatabase(mongoDbName);
var attendees = database.GetCollection<Attendee>("Attendees");

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/", () =>
{
    var html = """
    <!DOCTYPE html>
    <html>
    <head><title>Conference Attendees</title>
    <style>body{font-family:Arial;max-width:600px;margin:40px auto;padding:0 20px}input{width:100%;padding:10px;margin:5px 0}button{padding:10px 20px;background:#0078d4;color:white;border:none;cursor:pointer}li{margin:8px 0;padding:10px;background:#f3f3f3;display:flex;justify-content:space-between}</style>
    </head>
    <body>
    <h1>Conference Attendees</h1>
    <input id="name" placeholder="Name" />
    <input id="email" placeholder="Email" />
    <input id="company" placeholder="Company (optional)" />
    <button onclick="add()">Add Attendee</button>
    <p id="msg"></p>
    <h2>List</h2>
    <ul id="list"></ul>
    <script>
    async function load(){
      const r = await fetch('/attendees');
      const data = await r.json();
      document.getElementById('list').innerHTML = data.map(a => `<li><span><b>${a.name}</b> - ${a.email} ${a.company||''}</span><button onclick="del('${a.id}')">Delete</button></li>`).join('');
    }
    async function add(){
      const name=document.getElementById('name').value;
      const email=document.getElementById('email').value;
      const company=document.getElementById('company').value;
      if(!name||!email){document.getElementById('msg').innerText='Name and Email are required';return;}
      await fetch('/attendees',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({name,email,company})});
      document.getElementById('msg').innerText='Added!';
      document.getElementById('name').value='';document.getElementById('email').value='';document.getElementById('company').value='';
      load();
    }
    async function del(id){ await fetch('/attendees/'+id,{method:'DELETE'}); load(); }
    load();
    </script>
    </body></html>
    """;
    return Results.Content(html, "text/html");
});

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/attendees", async () =>
{
    return await attendees.Find(_ => true).ToListAsync();
})
.WithName("GetAttendees");

app.MapGet("/attendees/{id}", async (string id) =>
{
    if (!ObjectId.TryParse(id, out var objectId))
        return Results.BadRequest("Invalid id");
    var attendee = await attendees.Find(a => a.Id == objectId).FirstOrDefaultAsync();
    return attendee is null ? Results.NotFound() : Results.Ok(attendee);
})
.WithName("GetAttendeeById");

app.MapPost("/attendees", async (Attendee input) =>
{
    input.Id = ObjectId.Empty;
    input.CreatedAt = DateTime.UtcNow;
    await attendees.InsertOneAsync(input);
    return Results.Created($"/attendees/{input.Id}", input);
})
.WithName("CreateAttendee");

app.MapDelete("/attendees/{id}", async (string id) =>
{
    if (!ObjectId.TryParse(id, out var objectId))
        return Results.BadRequest("Invalid id");
    var result = await attendees.DeleteOneAsync(a => a.Id == objectId);
    return result.DeletedCount == 0 ? Results.NotFound() : Results.NoContent();
})
.WithName("DeleteAttendee");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public class Attendee
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Company { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}