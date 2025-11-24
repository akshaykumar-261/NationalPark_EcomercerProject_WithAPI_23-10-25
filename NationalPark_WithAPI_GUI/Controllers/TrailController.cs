using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NationalPark_WithAPI_GUI.Models;
using NationalPark_WithAPI_GUI.Models.ViewModel;
using NationalPark_WithAPI_GUI.Repostary.IRepostary;
using NationalPark_WithAPI_GUI.Utilitry;
using static NationalPark_WithAPI_GUI.Models.Trail;

namespace NationalPark_WithAPI_GUI.Controllers
{
    public class TrailController : Controller
    {
        private readonly ITrailRepostary _trailRepostary;
        private readonly INationalParkRepostary _nationalParkRepostary;

        public TrailController(ITrailRepostary trailRepostary, INationalParkRepostary nationalParkRepostary)
        {
            _trailRepostary = trailRepostary;
            _nationalParkRepostary = nationalParkRepostary;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region API CALLS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var allTrails = await _trailRepostary.GetAllAsync(SD.TrailAPIPath);
            return Json(new { data = allTrails });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var status = await _trailRepostary.DeleteAsync(SD.TrailAPIPath, id);
                if (status)
                return Json(new { success = true, message = "Data Deleted Sucessfuly" });
            return Json(new { success = false, message = "Something went wrong while deleting data" });
        }
        #endregion

        public async Task<IActionResult> Upsert(int? id)
        {
            var nationalParkList = await _nationalParkRepostary.GetAllAsync(SD.NationalParkAPIPath);
            TrailVM trailVM = new TrailVM()
            {
                Trail = new Trail(),
                NationalParkList = nationalParkList.Select(np => new SelectListItem()
                {
                    Text = np.Name,
                    Value = np.Id.ToString()
                })
            };
            if (id == null) return View(trailVM);
            trailVM.Trail = await _trailRepostary.GetAsync(SD.TrailAPIPath, id.GetValueOrDefault());
            return View(trailVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(TrailVM trailVM)
        {
            if (trailVM == null) return BadRequest();
            if(!ModelState.IsValid) return View(trailVM);
            if (trailVM.Trail.Id == 0)
                await _trailRepostary.CreateAsync(SD.TrailAPIPath, trailVM.Trail);
            else
                await _trailRepostary.UpdateAsync(SD.TrailAPIPath, trailVM.Trail);
            return RedirectToAction(nameof(Index));
        }
    }
}
