
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Controllers
{
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var rooms = await _context.Rooms
                .Include(room => room.RoomType)
                .ToListAsync();

            return View(rooms);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.RoomTypes = new SelectList(
                _context.RoomTypes
                    .Where(roomType => roomType.IsActive)
                    .ToList(),
                "RoomTypeId",
                "Name"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room room)
        {

            bool roomExists = await _context.Rooms
    .AnyAsync(existingRoom =>
        existingRoom.RoomNumber == room.RoomNumber);

            if (roomExists)
            {
                ModelState.AddModelError(
                    "RoomNumber",
                    "This room number already exists.");
            }
            if (ModelState.IsValid)
            {
                _context.Rooms.Add(room);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoomTypes = new SelectList(
                _context.RoomTypes
                    .Where(roomType => roomType.IsActive)
                    .ToList(),
                "RoomTypeId",
                "Name"
            );

            return View(room);
        }



        // Display Edit Room Form
        public async Task<IActionResult> Edit(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
            {
                return NotFound();
            }

            ViewBag.RoomTypes = new SelectList(
                await _context.RoomTypes
                    .Where(roomType => roomType.IsActive)
                    .ToListAsync(),
                "RoomTypeId",
                "Name",
                room.RoomTypeId
            );

            return View(room);
        }

        // Update Room
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (id != room.RoomId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Rooms.Update(room);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoomTypes = new SelectList(
                await _context.RoomTypes
                    .Where(roomType => roomType.IsActive)
                    .ToListAsync(),
                "RoomTypeId",
                "Name",
                room.RoomTypeId
            );

            return View(room);
        }

        // Display Delete Confirmation Page
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _context.Rooms
                .Include(room => room.RoomType)
                .FirstOrDefaultAsync(room => room.RoomId == id);

            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
            {
                return NotFound();
            }

            bool hasBookings = await _context.Bookings
                .AnyAsync(booking => booking.RoomId == id);

            if (hasBookings)
            {
                TempData["Error"] = "This room cannot be deleted because bookings exist.";
                return RedirectToAction(nameof(Index));
            }

            _context.Rooms.Remove(room);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Room deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

    }
}
