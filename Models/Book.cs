namespace LmsApi.models;

public class Book
{
    public int Id{get;set;}
    public string Title{get;set;}
    public string Description{get;set;}
    public string Author{get;set;}
    public Category CategoryId {get;set;}
    public int? AuthorId {get;set;}
    public string? CoverImagePath {get;set;}
    public bool IsActive {get;set;} = true;
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;

}