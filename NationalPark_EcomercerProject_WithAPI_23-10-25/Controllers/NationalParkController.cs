using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model.DTOS;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Controllers
{
    [Route("api/NationalPark")]
    [ApiController]
    //[Authorize]
    public class NationalParkController : Controller
    {
        private readonly INationalParkRepostary _nationalParkRepostary;
        private readonly IMapper _mapper;
        public NationalParkController(INationalParkRepostary nationalParkRepostary,IMapper mapper)
        {
            _nationalParkRepostary = nationalParkRepostary;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GetNationalParks()
        {
            var nationalParkList = _nationalParkRepostary.GetNationalParks().Select(_mapper.Map<NationalParkDto>);
            return Ok(nationalParkList);
        }
        [HttpGet("{nationalParkId:int}",Name ="GetNationalParks")]
        public IActionResult GetNationParks(int nationalParkId)
        {
            var nationalPark = _nationalParkRepostary.GetNationalPark(nationalParkId);
            if (nationalPark == null) return NotFound();
            var nationalParkdto = _mapper.Map<NationalPark, NationalParkDto>(nationalPark);
            var nationalParkDto = _mapper.Map<NationalParkDto>(nationalPark);
            return Ok(nationalParkDto);
        }
        [HttpPost]
        public IActionResult CreateNationalPark([FromBody]NationalParkDto nationalParkDto)
        {
            if (nationalParkDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            if(_nationalParkRepostary.NationalParkExists(nationalParkDto.Name))
            {
                ModelState.AddModelError("", "National Park In db !!!");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            var nationalPark = _mapper.Map<NationalPark>(nationalParkDto);
            if (!_nationalParkRepostary.CreateNationalPark(nationalPark))
            {
                ModelState.AddModelError("", "Something Went Wrong While Creating NP:" + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateNationalPark([FromBody]NationalParkDto nationalParkDto)
        {
            if (nationalParkDto == null) return BadRequest();//400
            if (!ModelState.IsValid) return BadRequest();
            var nationalPark = _mapper.Map<NationalParkDto, NationalPark>(nationalParkDto);
            if(!_nationalParkRepostary.UpdateNationalPark(nationalPark))
            {
               ModelState.AddModelError("","Something Went Wrong While Updating NP:" + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return NoContent(); //204
        }
        [HttpDelete("{nationalParkId:int}")]
        public IActionResult DeleteNationalPark(int nationalParkId)
        {
            if(!_nationalParkRepostary.NationalParkExists(nationalParkId)) return NotFound();
            var nationalPark = _nationalParkRepostary.GetNationalPark(nationalParkId);
            if(nationalPark == null) return NotFound();
            if(! _nationalParkRepostary.DeleteNationalPark(nationalPark))
            {
                ModelState.AddModelError("", "Smoething Went Wrong While Delete NP :" + nationalPark.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return Ok();
        }
    }
}
