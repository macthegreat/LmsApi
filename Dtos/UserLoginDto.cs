using LmsApi.models;

namespace LmsApi.Dtos;

public class UserLoginDto
{
    public string PhoneNumber { get; set; }
    public string Password { get; set; }

}