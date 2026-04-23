using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaTickets.Models;

namespace SistemaTickets.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ComentariosController : ControllerBase
    {
        private readonly TicketsContext _context;

        public ComentariosController(TicketsContext context)
        {
            _context = context;
        }

        // GET: api/comentarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comentario>>> GetComentarios()
        {
            return await _context.Comentarios.ToListAsync();
        }

        // GET por ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Comentario>> GetComentario(int id)
        {

            var comentario = await _context.Comentarios.FindAsync(id);

            if (comentario == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = $"No se encontró el registro con id {id}",
                    Data = null
                });
            }

            return Ok(new ApiResponse<Comentario>
            {
                Success = true,
                Message = "OK",
                Data = comentario
            });

        }

        // GET comentarios por ticket (MUY IMPORTANTE)
        [HttpGet("ticket/{ticketId}")]
        public async Task<ActionResult<IEnumerable<Comentario>>> GetByTicket(int ticketId)
        {
            var comentarios = await _context.Comentarios
                .Where(c => c.IdTicket == ticketId)
                .ToListAsync();

            return comentarios;
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<Comentario>> CreateComentario(Comentario comentario)
        {
            comentario.CreadoEn = DateTime.Now;

            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetComentario), new { id = comentario.Id }, comentario);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComentario(int id, Comentario comentario)
        {
            if (id != comentario.Id)
                return BadRequest();

            var existing = await _context.Comentarios.FindAsync(id);

            if (existing == null)
                return NotFound();

            existing.IdTicket = comentario.IdTicket;
            existing.Comentario1 = comentario.Comentario1;
            existing.CreadoPor = comentario.CreadoPor;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComentario(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);

            if (comentario == null)
                return NotFound();

            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();

            return NoContent();
        }



    }
}
