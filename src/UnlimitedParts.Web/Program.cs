var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/", () => Results.Content(
    $"<h1>{Storefront.Title}</h1>",
    "text/html; charset=utf-8"));

app.Run();

public static class Storefront
{
    public const string Title = "Unlimited Parts - каталог";
}
