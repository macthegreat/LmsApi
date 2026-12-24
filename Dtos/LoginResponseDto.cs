using LmsApi.models;

namespace LmsApi.Dtos;

public class LoginResponseDto
{
    public string AccessToken {get;set;}=string.Empty;

    public string TokenType {get;set;} ="Bearer";

    public DateTime ExpiresAtUtc {get;set;}
    
}