using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlunosApi.Data;
using AlunosApi.Models;

namespace AlunosApi.Controllers
{
    [ApiController]
    [Route("api/alunos")]
    [Authorize]
    public class AlunosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlunosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get() =>
            Ok(await _context.Alunos.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            return aluno == null ? NotFound() : Ok(aluno);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Aluno aluno)
        {
            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();
            return Created("", aluno);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Aluno aluno)
        {
            if (id != aluno.Id) return BadRequest();

            _context.Entry(aluno).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(aluno);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null) return NotFound();

            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
