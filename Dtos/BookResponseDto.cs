using LmsApi.models;

namespace LmsApi.Dtos;
public record BookResponseDto(
    int Id,
    string Title,
    string Description,
    string Author

);