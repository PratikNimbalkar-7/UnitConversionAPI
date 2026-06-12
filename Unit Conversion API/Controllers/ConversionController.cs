using Microsoft.AspNetCore.Mvc;
using Unit_Conversion_API.Models;
using Unit_Conversion_API.Service;

namespace Unit_Conversion_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConversionController : ControllerBase
    {
        private readonly IConversionService _service;

        public ConversionController(IConversionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Convert(ConversionRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new
                    {
                        Message = "Request cannot be null."
                    });
                }

                var result = await _service.ConvertAsync(request);

                return Ok(new
                {
                    Success = true,
                    Message = "Conversion completed successfully.",
                    Data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Success = false,
                        Message = "An unexpected error occurred.",
                        Error = ex.Message
                    });
            }
        }
    }
}