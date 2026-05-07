using Microsoft.AspNetCore.Mvc;
using MovieBookingAppDemo.Data;
using Microsoft.EntityFrameworkCore;
using MovieBookingAppDemo.Models;


namespace MovieBookingAppDemo.Controllers
{
    public class BookingSummaryController : Controller
    {
        //connect to the database
        private readonly DataContext _context;

        //uses dependency injection to automaticlly make the connection
        public BookingSummaryController(DataContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index(String search)
        {

            //load information from database
            var bookings = _context.TicketBookings
                .Include(b => b.Movie)
                .Include(b => b.Cinema)
                .AsQueryable();     //makes data filterarable 

            //search filter(Booking ID or Movir Title)
            if(!string.IsNullOrEmpty(search))       //only run search if usser typed something
            {
                bookings = bookings.Where(b =>
                b.TicketBookingId.ToString().Contains(search) ||
                b.Movie.Title.Contains(search));
                
            }

            //Map to viewModel (Combining data from 3 tables into 1)
            var results = await bookings.Select(b => new BookingSummary
            {
                BookingId = b.TicketBookingId,
                BookingDate = b.ShowDate,

                MovieTitle = b.Movie.Title,
                MovieGenre = b.Movie.Genre,

                CinemaName = b.Cinema.Name,
                CinemaLocation = b.Cinema.Location
            }).ToListAsync(); // execute quary and store results in a list 

            //sends the rusults (ie. the list) to the view
            return View(results);

        }
    }
}
