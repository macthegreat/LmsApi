using LmsApi.models;
using Microsoft.EntityFrameworkCore;

namespace LmsApi.Data;

public class LmsDbContext(DbContextOptions<LmsDbContext> dbContext) : DbContext(dbContext)
{
   public DbSet<Book> Books => Set<Book>();
   public DbSet<Author> Authors =>Set<Author>();
}