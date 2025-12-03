using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAppWithAdo.Data.Interface;
using WebAppWithAdo.Models;

namespace WebAppWithAdo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollment _enrollmentRepo;

        public EnrollmentController(IEnrollment enrollmentRepo)
        {
            _enrollmentRepo = enrollmentRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _enrollmentRepo.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var product = await _enrollmentRepo.GetByIdAsync(id);
                return product is null ? NotFound() : Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(Enrollment enrollment)
        {
            try
            {
                await _enrollmentRepo.CreateAsync(enrollment);
                return Ok("enrollment added successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(Enrollment enrollment)
        {
            try
            {
                await _enrollmentRepo.UpdateAsync(enrollment);
                return Ok("enrollment updated successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

  
    }
}
