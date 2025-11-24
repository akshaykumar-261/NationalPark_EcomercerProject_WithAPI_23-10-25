using Microsoft.AspNetCore.Mvc;
using NationalPark_WithAPI_GUI.Models;
using NationalPark_WithAPI_GUI.Repostary.IRepostary;
using NationalPark_WithAPI_GUI.Utilitry;
using System.Threading.Tasks;

namespace NationalPark_WithAPI_GUI.Controllers
{
    public class NationalParkController : Controller
    {
        private readonly INationalParkRepostary _nationalParkRepostary;
        public NationalParkController(INationalParkRepostary nationalParkRepostary)
        {
            _nationalParkRepostary = nationalParkRepostary;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Json(new { data = await _nationalParkRepostary.GetAllAsync(SD.NationalParkAPIPath) });
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var status = await _nationalParkRepostary.DeleteAsync(SD.NationalParkAPIPath, id);
            if (status)
                return Json(new { success = true, message = "Data Delete Successfuly" });
            return Json(new { success = false, message = "Something Went wrong while deleting data" });
        }
        #endregion
        public async Task<IActionResult> Upsert(int? id)
        {
            NationalPark nationalPark = new NationalPark();
            if (id == null) return View(nationalPark);
            nationalPark = await _nationalParkRepostary.GetAsync(SD.NationalParkAPIPath, id.GetValueOrDefault());
            if (nationalPark == null) return NotFound();
            return View(nationalPark);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(NationalPark nationalPark)
        {
            if(nationalPark == null) return BadRequest();
            if(!ModelState.IsValid) return View(nationalPark);
            //***
            var files = HttpContext.Request.Form.Files;
            if(files.Count()>0)
            {
                byte[] p1 = null;
                using (var fs = files[0].OpenReadStream())
                {
                    using (var ms = new MemoryStream()) 
                    {
                        fs.CopyTo(ms);
                        p1 = ms.ToArray();
                    }
                }
                nationalPark.Picture = p1;
            }
            else
            {
                var nationalParkInDb = await _nationalParkRepostary.GetAsync(SD.NationalParkAPIPath, nationalPark.Id);
                nationalPark.Picture = nationalParkInDb.Picture;
            }
            //***
            if (nationalPark.Id == 0)
                await _nationalParkRepostary.CreateAsync(SD.NationalParkAPIPath, nationalPark);
            else
                await _nationalParkRepostary.UpdateAsync(SD.NationalParkAPIPath, nationalPark);
            return RedirectToAction(nameof(Index));
        }


    }
}

