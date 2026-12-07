
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display All Bookings
        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings
                .Include(booking => booking.Guest)
                .Include(booking => booking.Room)
                    .ThenInclude(room => room!.RoomType)
                .OrderByDescending(booking => booking.BookingDate)
                .ToListAsync();

            return View(bookings);
        }


        // Display Booking Details
        public async Task<IActionResult> Details(int id)
        {
            var booking = await _context.Bookings
                .Include(booking => booking.Guest)
                .Include(booking => booking.Room)
                    .ThenInclude(room => room!.RoomType)
                .FirstOrDefaultAsync(booking => booking.BookingId == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }


        // Display Create Booking Form
        public async Task<IActionResult> Create()
        {
            await LoadAvailableRooms();

            BookingViewModel model = new BookingViewModel();

            model.CheckInDate = DateTime.Today;
            model.CheckOutDate = DateTime.Today.AddDays(1);
            model.NumberOfGuests = 1;

            return View(model);
        }

        // Save Booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadAvailableRooms(model.RoomId);
                return View(model);
            }

            if (model.CheckInDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "CheckInDate",
                    "Check-in date cannot be in the past.");
            }

            if (model.CheckOutDate.Date <= model.CheckInDate.Date)
            {
                ModelState.AddModelError(
                    "CheckOutDate",
                    "Check-out date must be after check-in date.");
            }

            if (!ModelState.IsValid)
            {
                await LoadAvailableRooms(model.RoomId);
                return View(model);
            }

            var room = await _context.Rooms
                .Include(room => room.RoomType)
                .FirstOrDefaultAsync(room =>
                    room.RoomId == model.RoomId &&
                    room.IsAvailable &&
                    room.RoomType != null &&
                    room.RoomType.IsActive);

            if (room == null)
            {
                ModelState.AddModelError(
                    "RoomId",
                    "Selected room is not available.");

                await LoadAvailableRooms(model.RoomId);
                return View(model);
            }

            if (model.NumberOfGuests > room.RoomType!.Capacity)
            {
                ModelState.AddModelError(
                    "NumberOfGuests",
                    "Number of guests exceeds room capacity.");

                await LoadAvailableRooms(model.RoomId);
                return View(model);
            }

            bool hasOverlap = await _context.Bookings.AnyAsync(booking =>
                booking.RoomId == model.RoomId &&
                booking.BookingStatus != "Cancelled" &&
                model.CheckInDate.Date < booking.CheckOutDate.Date &&
                model.CheckOutDate.Date > booking.CheckInDate.Date);

            if (hasOverlap)
            {
                ModelState.AddModelError(
                    "RoomId",
                    "This room is already booked for the selected dates.");

                await LoadAvailableRooms(model.RoomId);
                return View(model);
            }

            int numberOfNights =
                (model.CheckOutDate.Date - model.CheckInDate.Date).Days;

            decimal totalAmount =
                room.RoomType.BasePricePerNight * numberOfNights;

            Guest? guest = await _context.Guests
    .FirstOrDefaultAsync(item => item.Email == model.Email);

            if (guest == null)
            {
                guest = new Guest
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address
                };

                _context.Guests.Add(guest);
            }
            else
            {
                guest.FullName = model.FullName;
                guest.PhoneNumber = model.PhoneNumber;
                guest.Address = model.Address;
            }

            await _context.SaveChangesAsync();

            Booking booking = new Booking
            {
                GuestId = guest.GuestId,
                RoomId = room.RoomId,
                CheckInDate = model.CheckInDate.Date,
                CheckOutDate = model.CheckOutDate.Date,
                NumberOfGuests = model.NumberOfGuests,
                TotalAmount = totalAmount,
                BookingStatus = "Pending",
                BookingDate = DateTime.Now
            };

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Booking created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Load Available Rooms
        private async Task LoadAvailableRooms(int? selectedRoomId = null)
        {
            var rooms = await _context.Rooms
                .Include(room => room.RoomType)
                .Where(room =>
                    room.IsAvailable &&
                    room.RoomType != null &&
                    room.RoomType.IsActive)
                .OrderBy(room => room.RoomNumber)
                .ToListAsync();

            ViewBag.Rooms = new SelectList(
                rooms.Select(room => new
                {
                    room.RoomId,
                    DisplayName = room.RoomNumber + " - " +
                                  room.RoomType!.Name + " - ₹" +
                                  room.RoomType.BasePricePerNight + " / Night"
                }),
                "RoomId",
                "DisplayName",
                selectedRoomId
            );



        }
        // Confirm Booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            Booking? booking = await _context.Bookings
                .FirstOrDefaultAsync(item => item.BookingId == id);

            if (booking == null)
            {
                return NotFound();
            }

            if (booking.BookingStatus != "Pending")
            {
                TempData["Error"] = "Only pending bookings can be confirmed.";
                return RedirectToAction(nameof(Index));
            }

            booking.BookingStatus = "Confirmed";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Booking confirmed successfully.";

            return RedirectToAction(nameof(Index));
        }


        // Cancel Booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            Booking? booking = await _context.Bookings
                .FirstOrDefaultAsync(item => item.BookingId == id);

            if (booking == null)
            {
                return NotFound();
            }

            if (booking.BookingStatus == "Cancelled")
            {
                TempData["Error"] = "Booking is already cancelled.";
                return RedirectToAction(nameof(Index));
            }

            booking.BookingStatus = "Cancelled";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Booking cancelled successfully.";

            return RedirectToAction(nameof(Index));
        }

    }
}
