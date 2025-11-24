using Microsoft.AspNetCore.Mvc.Rendering;

namespace NationalPark_WithAPI_GUI.Models.ViewModel
{
    public class TrailVM
    {
        public IEnumerable<SelectListItem> NationalParkList { get; set; }
        public Trail Trail { get; set; }
    }
}
