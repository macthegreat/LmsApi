using LmsApi.models;

namespace LmsApi.Query;

public class BookQuery
{
  
    public string? Author {get; set;}
    public int Page {get; set;} = 1 ;
    public int PageSize {get;set;} = 3;
}