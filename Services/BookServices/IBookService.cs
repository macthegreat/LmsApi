using LmsApi.models;
using LmsApi.Dtos;

namespace LmsApi.Services.BookServices;

public interface IBookService
{
    List<Book> GetAllBook();
    Book? GetBookById(int id);
    Book? UpdateBook(int id,BookUpdateDto bookUpdateDto);
    Book CreateNewBook(BookRequestDto bookRequestDto);
    string DeleteBook(int id);
    
}