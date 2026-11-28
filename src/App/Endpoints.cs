namespace App;

public static class Endpoints
{
    public const string Version = "0.0.0";

    public static void MapApi(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", () => new Health("ok", Version));

        var v1 = app.MapGroup("/api/v1");

        v1.MapGet("/items", (ItemService items) => items.List());

        v1.MapPost("/items", (ItemCreate body, ItemService items) =>
        {
            try
            {
                var item = items.Create(body.Name);

                return Results.Created($"/api/v1/items/{item.Id}", item);
            }
            catch (InvalidItemException e)
            {
                return Results.Json(new { error = e.Message }, statusCode: StatusCodes.Status422UnprocessableEntity);
            }
        });

        v1.MapGet("/items/{id}", (string id, ItemService items) =>
            int.TryParse(id, out var key) && items.Get(key) is { } item
                ? Results.Ok(item)
                : Results.Json(new { error = $"item {id} not found" }, statusCode: StatusCodes.Status404NotFound));
    }
}
