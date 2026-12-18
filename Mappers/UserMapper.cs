using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Enums;

namespace LmsApi.Mappers;

public static class UserMapper
{
    public static UserResponseDto toUserDto(this User user)
    {
        return new UserResponseDto(

            user.FullName,
            user.Email,
            user.UserRole
        );
    }
    
}