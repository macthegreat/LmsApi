using LmsApi.Enums;
using LmsApi.models;

namespace LmsApi.Dtos;

public record UserResponseDto
(
    string FullName,
    string Email,
    UserRole UserRole
);
  