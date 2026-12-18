using System.ComponentModel.DataAnnotations;
using LmsApi.Enums;
using LmsApi.models;
using LmsApi.Validation;

namespace LmsApi.Dtos;

public class UpdateUserDto
{
    [Required]
    public string FullName {get;set;}
    [Required]
    [Email]
    public string Email{get;set;}
    
    public UserRole UserRole {get;set;}

}