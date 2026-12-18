using LmsApi.models;

namespace LmsApi.Dtos;
public record BookUpdateDto(
    string Title,
    string Description,
    string Author

);