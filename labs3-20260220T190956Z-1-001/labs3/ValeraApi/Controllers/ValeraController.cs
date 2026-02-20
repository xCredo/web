using Microsoft.AspNetCore.Mvc;
using ValeraApi.Services;
using ValeraApi.Models;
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
        public ActionResult<IEnumerable<Valera>> GetAll([FromQuery] string? name)
        {
            return Ok(_service.GetAllValeras(name));
        }

        [HttpGet("{id}")]
        public ActionResult<Valera> Get(int id)
        {
            var v = _service.GetValeraById(id);
            if (v == null) return NotFound();
            return Ok(v);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateValeraDto dto)
        {
            _service.CreateValera(dto.Name);
            return Ok();
        }

        // POST api/valera/5/action?type=work
        [HttpPost("{id}/action")]
        public IActionResult Action(int id, [FromQuery] string type)
        {
            try
            {
                _service.PerformAction(id, type);
                return Ok(_service.GetValeraById(id)); // Возвращаем обновленного Валеру
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Ошибка валидации (пьяный на работе)
            }
        }
    }
}