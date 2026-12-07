
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display All Payments
        public async Task<IActionResult> Index()
        {
            var payments = await _context.Payments
                .Include(payment => payment.Booking)
                    .ThenInclude(booking => booking!.Guest)
                .Include(payment => payment.Booking)
                    .ThenInclude(booking => booking!.Room)
                .OrderByDescending(payment => payment.PaymentDate)
                .ToListAsync();

            return View(payments);
        }

        // Display Payment Details
        public async Task<IActionResult> Details(int id)
        {
            var payment = await _context.Payments
                .Include(payment => payment.Booking)
                    .ThenInclude(booking => booking!.Guest)
                .Include(payment => payment.Booking)
                    .ThenInclude(booking => booking!.Room)
                        .ThenInclude(room => room!.RoomType)
                .FirstOrDefaultAsync(payment => payment.PaymentId == id);

            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // Display Create Payment Form
        //public async Task<IActionResult> Create()
        //{
        //    var bookings = await _context.Bookings
        //        .Include(booking => booking.Guest)
        //        .Include(booking => booking.Room)
        //        .Where(booking => booking.BookingStatus != "Cancelled")
        //        .OrderByDescending(booking => booking.BookingDate)
        //        .ToListAsync();

        //    ViewBag.Bookings = new SelectList(
        //        bookings.Select(booking => new
        //        {
        //            booking.BookingId,
        //            DisplayName = "Booking #" + booking.BookingId +
        //                          " - " + booking.Guest!.FullName +
        //                          " - Room " + booking.Room!.RoomNumber +
        //                          " - ₹" + booking.TotalAmount
        //        }),
        //        "BookingId",
        //        "DisplayName"
        //    );

        //    return View();
        //}


        // Display Create Payment Form
        public async Task<IActionResult> Create()
        {
            await LoadBookings();

            return View();
        }



        // Save Payment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            if (!ModelState.IsValid)
            {
                await LoadBookings();
                return View(payment);
            }

            Booking? booking = await _context.Bookings
                .FirstOrDefaultAsync(item =>
                    item.BookingId == payment.BookingId &&
                    item.BookingStatus != "Cancelled");

            if (booking == null)
            {
                ModelState.AddModelError(
                    "BookingId",
                    "Selected booking is not available.");

                await LoadBookings();
                return View(payment);
            }

            payment.Amount = booking.TotalAmount;

            payment.PaymentDate = DateTime.Now;

            _context.Payments.Add(payment);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Payment created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Update Payment Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string paymentStatus)
        {
            Payment? payment = await _context.Payments
                .FirstOrDefaultAsync(item => item.PaymentId == id);

            if (payment == null)
            {
                return NotFound();
            }

            if (paymentStatus != "Pending" &&
                paymentStatus != "Paid" &&
                paymentStatus != "Failed")
            {
                TempData["Error"] = "Invalid payment status.";
                return RedirectToAction(nameof(Index));
            }

            payment.PaymentStatus = paymentStatus;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Payment status updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Load Available Bookings
        private async Task LoadBookings()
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
        }


    }
}
