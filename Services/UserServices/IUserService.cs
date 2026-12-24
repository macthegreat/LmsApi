using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Query;

namespace LmsApi.Services.UserServices;

public interface IUserService
{
    List<User> GetAllUser(UserQuery userQuery);
    User? GetUserById(int id);
    User CreateNewUser(CreateUserDto createUserDto);
    User? UpdateUser(int id, UpdateUserDto updateUserDto);

    User? ActivateUser(int id,ActivateUser activateUser);

    User? FindByPhone(string PhoneNumber);
    string? DeleteUser(int id);
}