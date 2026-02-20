using Microsoft.AspNetCore.Mvc;
using ValeraApi.Services;
using ValeraApi.DTOs;

namespace ValeraApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ValeraController : ControllerBase
    {
        private readonly IValeraService _service;

        public ValeraController(IValeraService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<ValeraDto> Get()
        {
            var v = _service.GetValera();
            return new ValeraDto
            {
                Name = v.Name,
                Energy = v.Energy,
                IsHappy = v.IsHappy
            };
        }

        [HttpPost("work")]
        public IActionResult Work()
        {
            _service.Work();
            return Ok();
        }

        [HttpPost("rest")]
        public IActionResult Rest()
        {
            _service.Rest();
            return Ok();
        }
    }
}