using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleCrud.Data;
using SimpleCrud.Data.Dtos;
using SimpleCrud.Data.Models;

namespace SimpleCrud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompromissoController : ControllerBase
    {
        private readonly Context _context;

        public CompromissoController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<CompromissoReadDto>>> GetAllCompromissos() {
            var compromissos = await _context.Compromissos.Select(c => new CompromissoReadDto
            {
                Id = c.Id,
                Title = c.Title,
                DataInicio = c.DataInicio,
            })
                .ToListAsync();


            return Ok(compromissos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CompromissoReadDto>> GetCompromissos(int id)
        {
            var compromisso = await _context.Compromissos.FindAsync(id);

            if (compromisso == null)
                return NotFound();

            var dto = new CompromissoReadDto
            {
                Id = compromisso.Id,
                Title = compromisso.Title,
                DataInicio = compromisso.DataInicio,
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<CompromissoReadDto>> CeateCompromisso(CompromissoCreateDto compromissoCreateDto)
        {
            var compromisso = new Compromisso
            {
                Title = compromissoCreateDto.Title,
                DataInicio = compromissoCreateDto.DataInicio
            };

            _context.Compromissos.Add(compromisso);
            await _context.SaveChangesAsync();

            var response = new CompromissoReadDto
            {
                Title = compromisso.Title,
                DataInicio = compromisso.DataInicio
            };

            return Ok(response);
        }
    }
}
