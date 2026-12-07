
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingSystem.Models
{
    public class Booking : IValidatableObject
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public int GuestId { get; set; }

        [ForeignKey("GuestId")]
        public Guest? Guest { get; set; }

        [Required]
        public int RoomId { get; set; }

        [ForeignKey("RoomId")]
        public Room? Room { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        [Required]
        [Range(1, 20)]
        public int NumberOfGuests { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 999999)]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)]
        public string BookingStatus { get; set; } = "Pending";

        public DateTime BookingDate { get; set; } = DateTime.Now;

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (CheckInDate.Date < DateTime.Today)
            {
                yield return new ValidationResult(
                    "Check-in date cannot be in the past.",
                    new[] { nameof(CheckInDate) });
            }

            if (CheckOutDate.Date <= CheckInDate.Date)
            {
                yield return new ValidationResult(
                    "Check-out date must be after check-in date.",
                    new[] { nameof(CheckOutDate) });
            }
        }
    }
}
