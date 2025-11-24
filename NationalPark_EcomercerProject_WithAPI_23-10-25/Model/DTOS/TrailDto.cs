using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static NationalPark_EcomercerProject_WithAPI_23_10_25.Model.Trail;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Model.DTOS
{
    public class TrailDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Distance { get; set; }
        [Required]
        public string Elevation { get; set; }

       //public enum DifficultType { Easy, Moderate, Difficult }
        public DifficultType Difficulty { get; set; }
        public int NationalParkId { get; set; }
        [ForeignKey("NationalParkId")]
        public NationalPark NationalPark { get; set; }
    }
}
