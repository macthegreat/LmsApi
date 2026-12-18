namespace LmsApi.models;

public class Book
{
    public int Id{get;set;}
    public string Title{get;set;}
    public string Description{get;set;}
    public string Author{get;set;}
    
    //public bool BookStatus{get;set;} = true;
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;

}