namespace GameStore.Api.Dtos;
//DTO is a contract between client and server since it represents a shared agreement about how data is going to be transferrred and used
public record  GameDto
(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);
