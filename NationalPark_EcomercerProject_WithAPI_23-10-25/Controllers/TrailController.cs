using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model.DTOS;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Repostary.IRepostary;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Controllers
{
    [Route("api/trail")]
    [ApiController]
    //[Authorize]
    public class TrailController : Controller
    {
        private readonly ITrailRepostary _trailRepostar;
        private readonly IMapper _mapper;
        public TrailController(ITrailRepostary trailRepostary,IMapper mapper)
        {
            _trailRepostar = trailRepostary;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GetTrails()
        {
            return Ok(_trailRepostar.GetTrails().ToList().Select(_mapper.Map<TrailDto>));
        }
        [HttpGet("{trailId:int}",Name= "GetTrail")]
        public IActionResult GetTrail(int trailId)
        {
            var trail = _trailRepostar.GetTrail(trailId);
            if(trail == null) return NotFound();
            var trailDto = _mapper.Map<TrailDto>(trail);
            return Ok(trailDto);
        }
        [HttpPost]
        public IActionResult CreateTrail([FromBody] TrailDto trailDto)
        {
            if(trailDto == null) return BadRequest();
            if(!ModelState.IsValid) return BadRequest();
            if (_trailRepostar.TrailExists(trailDto.Name))
            {
                ModelState.AddModelError("", "Trail in Use!!!");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            var trail = _mapper.Map<Trail>(trailDto);
            if(!_trailRepostar.CreateTrail(trail))
            {
                ModelState.AddModelError("", "Unable To Create trail:" + trail.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return CreatedAtRoute("GetTrail", new { trailId = trail.Id },trail);
        }
        [HttpPut]
        public IActionResult UpdateTrail([FromBody]TrailDto trailDto)
        {
            if (trailDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            var trail = _mapper.Map<Trail>(trailDto);
            if(!_trailRepostar.UpdateTrail(trail))
            {
                ModelState.AddModelError("", "Unable to update trail:" + trail.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return NoContent();
        }
        [HttpDelete("{trailId:int}")]
        public IActionResult DeleteTrail(int trailId)
        {
            if(!_trailRepostar.TrailExists(trailId)) return BadRequest();
            var trail = _trailRepostar.GetTrail(trailId);
            if(trail == null) return NotFound();
            if(!_trailRepostar.DeleteTrail(trail))
            {
                ModelState.AddModelError("", "Unable to Delete trail:" + trail.Name);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            return Ok();
        }
    }
}
