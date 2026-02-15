namespace GameStore.api.Dtos;


// Dto is a contract between the client and the server. It is a data transfer object that is used to transfer data between the client and the server. It is a simple object that contains only the data that is needed to transfer between the client and the server. It is used to decouple the client and the server, so that the client does not need to know about the internal structure of the server. It is also used to improve performance by reducing the amount of data that is transferred between the client and the server.
public record class GameDto
(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);
