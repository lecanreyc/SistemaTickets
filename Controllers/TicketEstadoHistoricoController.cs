using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaTickets.Models;

namespace SistemaTickets.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketEstadoHistoricoController : ControllerBase
    {

        private readonly TicketsContext _context;

        public TicketEstadoHistoricoController(TicketsContext context)
        {
            _context = context;
        }

        // GET: api/historial
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketEstadosHistorico>>> GetAll()
        {
            return await _context.TicketEstadosHistoricos
                .OrderByDescending(h => h.CambiadoEn)
                .ToListAsync();
        }

        // GET por ID
        [HttpGet("{id}")]
        public async Task<ActionResult<TicketEstadosHistorico>> GetById(int id)
        {
            var item = await _context.TicketEstadosHistoricos.FindAsync(id);

            if (item == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = $"No se encontró el registro con id {id}",
                    Data = null
                });
            }

            return Ok(new ApiResponse<TicketEstadosHistorico>
            {
                Success = true,
                Message = "OK",
                Data = item
            });

            //return item;

        }

        // GET historial por ticket (MUY IMPORTANTE)
        [HttpGet("ticket/{ticketId}")]
        public async Task<ActionResult<IEnumerable<TicketEstadosHistorico>>> GetByTicket(int ticketId)
        {
            var historial = await _context.TicketEstadosHistoricos
                .Where(h => h.IdTicket == ticketId)
                .OrderByDescending(h => h.CambiadoEn)
                .ToListAsync();

            return historial;
        }

        // POST (registrar cambio de estado)
        [HttpPost]
        public async Task<ActionResult<TicketEstadosHistorico>> Create(TicketEstadosHistorico historial)
        {
            historial.CambiadoEn = DateTime.Now;

            _context.TicketEstadosHistoricos.Add(historial);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = historial.Id }, historial);
        }

        // PUT (opcional, normalmente no se usa mucho)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TicketEstadosHistorico historial)
        {
            if (id != historial.Id)
                return BadRequest();

            var existing = await _context.TicketEstadosHistoricos.FindAsync(id);

            if (existing == null)
                return NotFound();

            existing.IdTicket = historial.IdTicket;
            existing.IdEstadoAnterior = historial.IdEstadoAnterior;
            existing.IdEstadoNuevo = historial.IdEstadoNuevo;
            existing.CambiadoPor = historial.CambiadoPor;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE (solo admin normalmente)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TicketEstadosHistoricos.FindAsync(id);

            if (item == null)
                return NotFound();

            _context.TicketEstadosHistoricos.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
