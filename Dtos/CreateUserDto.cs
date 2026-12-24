using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;
using LmsApi.Enums;
using LmsApi.models;
using LmsApi.Validation;

namespace LmsApi.Dtos;

public class CreateUserDto
{
    [Required]
    [StringLength(20,MinimumLength = 3,ErrorMessage ="name should be between 3 and 20 chars")]
    public string FullName {get;set;}
    [Required]
    [Email]
    public string Email{get;set;}
    [Required]
    [EthiopianMobile]
    public string PhoneNumber{get;set;}
    [Required]
    public string Password{get;set;}
    public UserRole UserRole {get;set;}

}