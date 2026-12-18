using LmsApi.models;

namespace LmsApi.Dtos;
public record BookRequestDto(
    string Title,
    string Description,
    string Author

);