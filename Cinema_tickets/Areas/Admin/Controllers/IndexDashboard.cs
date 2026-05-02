using Cinema_tickets.Models;
using Cinema_tickets.Data;
using Cinema_tickets.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cinema_tickets.ViewModel;

namespace Cinema_tickets.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class IndexDashboard : Controller
    {
        ApplicationDbContext _context;

        public IndexDashboard(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardVM
            {
                MoviesCount = _context.Movies.Count(),
                UsersCount = _context.Users.Count(),
                BookingsCount = _context.Books.Count(),
                Revenue = _context.Books.Sum(x => x.TotalPrice)
            };

            return View(model);

        }
    }
}
