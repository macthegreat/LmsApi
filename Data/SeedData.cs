using System.Collections.Concurrent;
using System.Data.Common;
using System.Reflection;
using LmsApi.models;

namespace LmsApi.Data;

public  class SeedData
{
    public static List<Book> books = new List<Book>
    {
     //new Book{Id = 1, Author="mack", Description="this is test", Title="The taste of being brock"}  
    };
}