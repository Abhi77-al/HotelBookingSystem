
using System;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models
{
    public class BookingViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Guest Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(15)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Select Room")]
        public int RoomId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Check-in Date")]
        public DateTime CheckInDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Check-out Date")]
        public DateTime CheckOutDate { get; set; }

        [Required]
        [Range(1, 20)]
        [Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; }
    }
}
