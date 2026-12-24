using LmsApi.models;
using LmsApi.Dtos;
using LmsApi.Data;
using LmsApi.Query;


namespace LmsApi.Services.BookServices;
public class BookService : IBookService
{
    private readonly LmsDbContext _dbContext;

    public BookService(LmsDbContext lmsDbContext)
    {
        _dbContext = lmsDbContext;
    }
    public List<Book> GetAllBook(BookQuery query)
    {
        var result = _dbContext.Books
        .Where(b => query.Author == null || b.Author == query.Author)
        .Skip((1 - query.Page) * query.PageSize)
        .Take(query.PageSize)
        .ToList();
        
        return result;
    }
    public Book? GetBookById(int id)
    {
        var result = _dbContext.Books.FirstOrDefault(b => b.Id == id);
        return result;
    }
    public Book? UpdateBook(int id, BookUpdateDto bookUpdateDto)
    {
        var existingBook = _dbContext.Books.Find(id);
        if (existingBook == null)
        {
            return null;
        }

        existingBook.Title = bookUpdateDto.Title;
        existingBook.Author = bookUpdateDto.Author;
        existingBook.Description = bookUpdateDto.Description;
        _dbContext.SaveChanges();
        return existingBook;
    }
    public Book CreateNewBook(BookRequestDto bookRequestDto)
    {
        var newBook = new Book
        {
            Title = bookRequestDto.Title,
            Author = bookRequestDto.Author,
            Description = bookRequestDto.Description
        };
        _dbContext.Books.Add(newBook);
        _dbContext.SaveChanges();
        return newBook;
    }
    public bool DeleteBook(int id)
    {
        var DeletedBook = _dbContext.Books.Find(id);
        if (DeleteBook == null)
        {
            return false;
        }
        _dbContext.Remove(DeleteBook);
        _dbContext.SaveChanges();
        return true;
    }
}