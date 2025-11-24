using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TutoriumBD.Core.DTOs.Tutors;
using TutoriumBD.Core.DTOs.Tutors;
using TutoriumBD.Core.Wrappers;
using TutoriumBD.Services.Interfaces;

namespace TutoriumBD.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class TutorController : ControllerBase
    {
        private readonly ITutorService _tutorService;

        public TutorController(ITutorService tutorService)
        {
            _tutorService = tutorService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] CreateTutorRequestDto request)
        {
            // Validate files (optional)
            if (request.ProfilePicture == null || request.NIDPicture == null || request.UniversityIdCard == null)
                return BadRequest(ApiResponse.Fail("University ID Card, ProfilePicture and NIDPicture are required."));

            // Call service
            var tutor = await _tutorService.CreateTutorAsync(request);

            // Return response
            return Ok(ApiResponse.Ok(tutor, "Tutor created successfully."));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTutorRequestDto request)
        {
            request.Id = id;
            var tutor = await _tutorService.UpdateTutorAsync(request);
            return Ok(ApiResponse.Ok(tutor, "Tutor updated successfully."));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var tutor = await _tutorService.GetTutorByIdAsync(id);
            return tutor == null
                ? NotFound(ApiResponse.Fail("Tutor not found."))
                : Ok(ApiResponse.Ok(tutor));
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] string? subject, [FromQuery] string? location, [FromQuery] string? university)
        {
            var tutors = await _tutorService.SearchTutorsAsync(subject, location, university);
            return Ok(ApiResponse.Ok(tutors));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var tutors = await _tutorService.GetAllTutorsAsync();
            return Ok(ApiResponse.Ok(tutors));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _tutorService.DeleteTutorAsync(id);
            return Ok(ApiResponse.Ok(null, "Tutor deleted successfully."));
        }
    }
}
