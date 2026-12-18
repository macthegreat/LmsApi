using LmsApi.Dtos;
using LmsApi.models;
using Microsoft.EntityFrameworkCore;

namespace LmsApi.Services.AuthorServices;

public interface IAuthorService
{
     List <Author> GetAllAuthorAsync();
     Author? GetAuthorByIdAsync(int id);
     Author CreateNewAuthorAsync(CreateAuthorDto createAuthorDto);
     Author? UpdateAuthorAsync(int id,CreateAuthorDto createAuthorDto);
     bool DeleteAuthor(int id);
}