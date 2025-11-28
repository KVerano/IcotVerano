using Microsoft.EntityFrameworkCore;
using SmartLibrary.Models;

namespace SmartLibrary.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Faculty> Faculties { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // Inheritance: Student & Faculty inherit from User
            //modelBuilder.Entity<User>()
            //    .ToTable("User")
            //    .HasDiscriminator<string>("UserType")
            //    .HasValue<User>("User")
            //    .HasValue<Student>("Student")
            //    .HasValue<Faculty>("Faculty");
    
            //// Seed Books
            //modelBuilder.Entity<Book>().HasData(
            //    new Book("C# Programming", "Author A", 5) { Id = 1 },
            //    new Book("ASP.NET Core Guide", "Author B", 3) { Id = 2 }
            //);

            //// Seed Users
            //modelBuilder.Entity<Student>().HasData(
            //    //new Student("John Doe", "john@example.com") { Id = 1 },
            //    //new Student("Jane Smith", "jane@example.com") { Id = 2 }
            //);

            //modelBuilder.Entity<Faculty>().HasData(
            //    //new Faculty("Prof. Alan", "alan@school.com") { Id = 3 }
            //);
            base.OnModelCreating(modelBuilder);
        }
    }
}