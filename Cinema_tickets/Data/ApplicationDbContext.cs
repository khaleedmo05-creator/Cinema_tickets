using Cinema_tickets.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Cinema_tickets.ViewModel;

namespace Cinema_tickets.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Actors> Actors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<ApplicationUserOTP> ApplicationUserOTPs { get; set; }
        public DbSet<Cinema_tickets.ViewModel.ForgetPasswordVM> ForgetPasswordVM { get; set; } = default!;
        public DbSet<Cinema_tickets.ViewModel.ValidateOTPVM> ValidateOTPVM { get; set; } = default!;
        public DbSet<Cinema_tickets.ViewModel.NewPasswordVM> NewPasswordVM { get; set; } = default!;


    }
}