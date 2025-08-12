using LiteDB;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/hooks", async (HttpRequest req) =>
{
    using var ms = new MemoryStream();
    await req.Body.CopyToAsync(ms);
    var body = System.Text.Encoding.UTF8.GetString(ms.ToArray());
    using var db = new LiteDatabase("hooks.db");
    var col = db.GetCollection<Hook>("hooks");
    col.Insert(new Hook { Ts = DateTime.UtcNow, Body = body });
    return Results.Ok();
});

app.MapGet("/", () =>
{
    using var db = new LiteDatabase("hooks.db");
    var col = db.GetCollection<Hook>("hooks");
    var last = col.FindAll().OrderByDescending(h => h.Ts).Take(20);
    var html = "<h3>Últimos Webhooks</h3><ul>" + string.Join("", last.Select(h => $"<li><b>{h.Ts:O}</b><pre>{System.Net.WebUtility.HtmlEncode(h.Body)}</pre></li>")) + "</ul>";
    return Results.Text(html, "text/html");
});

app.Run();

class Hook { public int Id {get;set;} public DateTime Ts {get;set;} public string Body {get;set;} = ""; }
