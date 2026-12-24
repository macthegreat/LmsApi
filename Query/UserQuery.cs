using LmsApi.Enums;
using LmsApi.models;

namespace LmsApi.Query;

public class UserQuery
{
    public string? PhoneNumber {get; set;}
    public string? Email {get;set;}
    //public bool? IsActive{get;set;}
    public UserRole? UserRole{get;set;}
    public int Page {get; set;} = 1 ;
    public int PageSize {get;set;} = 10;

}