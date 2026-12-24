using LmsApi.models;
using Microsoft.EntityFrameworkCore;

namespace LmsApi.Data;

public class LmsDbContext(DbContextOptions<LmsDbContext> dbContext) : DbContext(dbContext)
{
   public DbSet<Book> Books => Set<Book>();
   public DbSet<Author> Authors =>Set<Author>();
   public DbSet<Loan> Loans =>Set<Loan>();
   public DbSet<User> Users =>Set<User>();
   public DbSet<Notification> Notifications => Set<Notification>();
   public DbSet<Category> Categories =>Set<Category>();

}