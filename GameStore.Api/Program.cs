using GameStore.Api.Dtos;
var builder = WebApplication.CreateBuilder(args); //builder provides different services
const string GetGameEndpointName = "GetGame";

var app = builder.Build(); //app is the host 

List<GameDto> games = [
    new (
        1,
        "The Legend of Zelda: Breath of the Wild",
        "Action-Adventure",
        59.99m,
        new DateOnly(2017, 3, 3)
    ),
    new (
        2,
        "God of War",
        "Action-Adventure",
        49.99m,
        new DateOnly(2018, 4, 20)
    ),
    new (
        3,
        "Red Dead Redemption 2",
        "Action-Adventure",
        39.99m,
        new DateOnly(2018, 10, 26)
    )
];


//GET /games
app.MapGet("/games", () => games);

//GET /games/1
app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id )).WithName(GetGameEndpointName);


//POST /games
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
    return Results.CreatedAtRoute(GetGameEndpointName, new {id = game.Id}, game);
});

// PUT /games/1

app.MapPut("/games/{id}", (int id, UpdateGameDto updatedGame) =>
{
    var index = games.FindIndex(games => games.Id == id );
    games[index] = new GameDto(
      id,
      updatedGame.Name,
      updatedGame.Genre,
      updatedGame.Price,
      updatedGame.ReleaseDate
    );
});

//DELETE /games/1
app.MapDelete("/games/{id}", (int id) =>
{
    games.RemoveAll(games => games.Id == id );
    return Results.NoContent();
});

app.Run();
