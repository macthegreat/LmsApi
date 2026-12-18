using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Query;

namespace LmsApi.Services.BookServices;

public interface IBookService
{
    List<Book> GetAllBook(BookQuery query);
    Book? GetBookById(int id);
    Book? UpdateBook(int id,BookUpdateDto bookUpdateDto);
    Book CreateNewBook(BookRequestDto bookRequestDto);
    bool DeleteBook(int id);
    
}