using LmsApi.Data;
using LmsApi.Dtos;
using LmsApi.models;
using Microsoft.EntityFrameworkCore;

namespace LmsApi.Services.AuthorServices;

public class AuthorService : IAuthorService
{
    private readonly LmsDbContext _Context;

    public AuthorService(LmsDbContext lmsDbContext)
    {
        _Context =lmsDbContext;
    }

    public  List<Author> GetAllAuthorAsync()
    {
        var result =_Context.Authors
        .ToList();

        return result;
    }

    public Author? GetAuthorByIdAsync(int id)
    {
        var result = _Context.Authors.Find(id);
        return result;
    }

    public Author CreateNewAuthorAsync(CreateAuthorDto createAuthorDto)
    {
        var newAuthor = new Author
        {
          FullName=createAuthorDto.FullNmae,
          Bio =createAuthorDto.Bio
        };

        _Context.Authors.Add(newAuthor);
        _Context.SaveChanges();

        return newAuthor;
    }

    public Author? UpdateAuthorAsync(int id, CreateAuthorDto createAuthorDto)
    {
        var existing =_Context.Authors.Find(id);
        if(existing == null)
        {
            return null;
        }

        existing.Bio =createAuthorDto.Bio;
        existing.FullName=createAuthorDto.FullNmae;

        _Context.SaveChanges();
        return existing;
    } 

    public bool DeleteAuthor(int id)
    {
        var result = _Context.Authors.Find(id);
        if(result == null)
        {
            return false;
        }
        _Context.Remove(result);
        return true;
    }

}