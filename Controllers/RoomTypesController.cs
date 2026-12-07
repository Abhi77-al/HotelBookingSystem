
using HotelBookingSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Controllers
{
    public class RoomTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var roomTypes = await _context.RoomTypes.ToListAsync();

            return View(roomTypes);
        }


        // Display Create Payment Form
        public async Task<IActionResult> Create()
        {
            var bookings = await _context.Bookings
                .Include(booking => booking.Guest)
                .Include(booking => booking.Room)
                .Where(booking => booking.BookingStatus != "Cancelled")
                .OrderByDescending(booking => booking.BookingDate)
                .ToListAsync();

            ViewBag.Bookings = new SelectList(
                bookings.Select(booking => new
                {
                    booking.BookingId,
                    DisplayName = "Booking #" + booking.BookingId +
                                  " - " + booking.Guest!.FullName +
                                  " - Room " + booking.Room!.RoomNumber +
                                  " - ₹" + booking.TotalAmount
                }),
                "BookingId",
                "DisplayName"
            );

            return View();
        }

    }
}
