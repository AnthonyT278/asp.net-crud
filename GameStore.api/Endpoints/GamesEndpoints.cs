using GameStore.api.Dtos;


namespace GameStore.api.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";
    private static readonly List<GameDto> games = [
    new GameDto(1, "The Legend of Zelda: Breath of the Wild", "Action-adventure", 59.99m, new DateOnly(2017, 3, 3)),
    new GameDto(2, "Super Mario Odyssey", "Platform", 59.99m, new DateOnly(2017, 10, 27)),
    new GameDto(3, "Red Dead Redemption 2", "Action-adventure", 59.99m, new DateOnly(2018, 10, 26)),
    new GameDto(4, "The Witcher 3: Wild Hunt", "Action role-playing", 39.99m, new DateOnly(2015, 5, 19)),
    new GameDto(5, "Minecraft", "Sandbox", 26.95m, new DateOnly(2011, 11, 18))
];

    public static void MapGamesEndpoints(this WebApplication app)
    {
         // GET /games
app.MapGet("/games", () => games);


// GET /games/1

app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id)).WithName(GetGameEndpointName);

// POST /games
app.MapPost("/games", (CreateGameDto newGame) =>
{
    GameDto game = new(
        games.Count + 1,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
    );

    games.Add(game);
    return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
});


// PUT /games/1
app.MapPut("/games/{id}", (int id, UpdateGameDto updateGame) =>
{
        var index = games.FindIndex(game => game.Id == id);

        if (index == -1)
        {
            return Results.NotFound();
        }

        games[index] = new GameDto(
            id,
            updateGame.Name,
            updateGame.Genre,
            updateGame.Price,
            updateGame.ReleaseDate
        );

        return Results.NoContent();
    });

    // DELETE /games/1
    app.MapDelete("/games/{id}", (int id) =>
    {
        games.RemoveAll(game => game.Id == id);
        return Results.NoContent();
    });

        }

}
