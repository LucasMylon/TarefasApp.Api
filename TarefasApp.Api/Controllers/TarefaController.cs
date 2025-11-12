using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using TarefasApp.Domain.Dtos;
using TarefasApp.Domain.Services;

namespace TarefasApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly ITarefaService _tarefaService;

        public TarefaController(ITarefaService tarefaService)
        {
            _tarefaService = tarefaService;
        }

        [HttpPost("Criar")]
        public IActionResult Criar([FromBody] TarefaRequest request)
        {
            if (request == null) return BadRequest();
            var response = _tarefaService.AddTarefa(request);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut("{id:guid}")]
        public IActionResult Put(Guid id, [FromBody] TarefaRequest request)
        {
            if (request == null) return BadRequest();
            var response = _tarefaService.UpdateTarefa(id, request);
            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            _tarefaService.DeleteTarefa(id);
            return NoContent();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var list = _tarefaService.GetAllTarefas();
            return Ok(list);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var item = _tarefaService.GetAllTarefas().FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }
    }
}
