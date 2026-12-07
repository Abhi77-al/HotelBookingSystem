
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingSystem.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required]
        public int RoomTypeId { get; set; }

        [ForeignKey("RoomTypeId")]
        public RoomType? RoomType { get; set; }

        [Required]
        public int FloorNumber { get; set; }
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 999999)]
        public decimal PricePerNight { get; set; }
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;
    }
}
