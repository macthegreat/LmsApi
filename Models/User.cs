using LmsApi.Enums;
namespace LmsApi.models;


public class User
{
    public int Id {get;set;}
    public string FullName{get;set;}
    public string Email{get;set;}
    public string PhoneNumber{get;set;}
    public string PasswordHash{get;set;}
    public UserRole UserRole{get;set;}
    public bool IsActive {get;set;} = true;
    public DateTime CreatedAt{get;set;}

}