using Microsoft.Data.Sqlite;

var app = WebApplication.CreateBuilder(args).Build();
var connectionString = app.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=parts.db";

using (var db = new SqliteConnection(connectionString))
{
    db.Open();
    using var command = db.CreateCommand();
    command.CommandText = """
        CREATE TABLE IF NOT EXISTS Products (
            Id INTEGER PRIMARY KEY,
            Name TEXT NOT NULL
        );
        INSERT OR IGNORE INTO Products (Id, Name)
        VALUES (1, 'Тормозные колодки');
        """;
    command.ExecuteNonQuery();
}

app.MapGet("/", () =>
{
    using var db = new SqliteConnection(connectionString);
    db.Open();
    using var command = db.CreateCommand();
    command.CommandText = "SELECT Name FROM Products WHERE Id = 1";
    var product = command.ExecuteScalar();

    return Results.Content(
        $"<h1>{Storefront.Title}</h1><p>Товар из базы: {product}</p>",
        "text/html; charset=utf-8");
});

app.Run();

public static class Storefront
{
    public const string Title = "Unlimited Parts — каталог запчастей";
}
