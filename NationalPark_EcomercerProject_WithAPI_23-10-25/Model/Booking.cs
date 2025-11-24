using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Model
{
    public class Booking
    {
        
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        public int Adults { get; set; }
        public int Children { get; set; }

        public DateTime VisitDate { get; set; }
        public int NationalParkId { get; set; }
        [ForeignKey("NationalParkId")]
        public NationalPark NationalPark { get; set; }
        public bool IsPaid { get; set; } = false;

    }
}
