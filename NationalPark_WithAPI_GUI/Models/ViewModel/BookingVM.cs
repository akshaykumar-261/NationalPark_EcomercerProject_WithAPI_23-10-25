using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_WithAPI_GUI.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NationalPark_WithAPI_GUI.Models.ViewModel
{
    public class BookingVM
    {
        public Booking Booking { get; set; }

        [Display(Name = "National Park")]
        public IEnumerable<NationalPark> NationalParkList { get; set; }

      
    }
}
