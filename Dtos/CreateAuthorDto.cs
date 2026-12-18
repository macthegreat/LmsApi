using LmsApi.models;

namespace LmsApi.Dtos;

public record CreateAuthorDto(
    string FullNmae,
    string Bio
);