namespace LmsApi.models;

public class Author
{
    public int Id {get;set;}
    public string FullName{get;set;}=string.Empty;
    public string Bio{get;set;}
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
}