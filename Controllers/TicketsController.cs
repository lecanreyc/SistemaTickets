
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaTickets.Models;
using SistemaTickets.Models.DTOs;

namespace SistemaTickets.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly TicketsContext _context;

        public TicketsController(TicketsContext context)
        {
            _context = context;
        }

        //Reporte para analisis del tiempo que lleva en resolver un ticket
        [HttpGet("analisis")]
        public async Task<IActionResult> GetMTTR()
        {
            var data = await _context.Tickets
                .Where(t => t.IdEstado == 1)
                .GroupBy(t => t.IdAplicacion)
                .Select(g => new
                {
                    IdAplicacion = g.Key,
                    Tiempo = g.Average(t =>
                        EF.Functions.DateDiffHour(t.CreadoEn, t.ActualizadoEn)
                    ),
                    TotalTicketsResueltos = g.Count()
                })
                .ToListAsync();

            return Ok(data);
        }


        //Filtros de acuerdo a parametros
        [HttpGet("filtrar")]
        //[HttpGet("{id:int}")]
        public async Task<IActionResult> Filtrar([FromQuery] TicketFiltroDto param)
        {
            var query = _context.Tickets.AsQueryable();

            //filtros varios
            if (!string.IsNullOrEmpty(param.IdEstado))
                query = query.Where(t => t.IdEstado == int.Parse(param.IdEstado));

            if (!string.IsNullOrEmpty(param.IdAplicacion))
                query = query.Where(t => t.IdAplicacion == int.Parse(param.IdAplicacion));

            if (!string.IsNullOrEmpty(param.IdPrioridad))
                query = query.Where(t => t.IdPrioridad == int.Parse(param.IdPrioridad));

            if (param.FechaInicio.HasValue)
                query = query.Where(t => t.CreadoEn >= param.FechaInicio.Value);

            if (param.FechaFin.HasValue)
                query = query.Where(t => t.CreadoEn <= param.FechaFin.Value);

            //Para ordenar de forma ascendente o descendente
            if (param.Direccion == "asc")
                query = query.OrderBy(t => EF.Property<object>(t, param.OrdenarPor));
            else
                query = query.OrderByDescending(t => EF.Property<object>(t, param.OrdenarPor));

            //Paginacion cuando los registros son demasiados y no caben en una sola pagina
            var total = await query.CountAsync();

            var data = await query
                .Skip((param.Page - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToListAsync();

            return Ok(new
            {
                Total = total,
                Page = param.Page,
                PageSize = param.PageSize,
                Data = data
            });
        }


        // GET: api/tickets
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetTickets()
        {
            return await _context.Tickets.ToListAsync();
        }

        // GET: api/tickets/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ticket>> GetTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = $"No se encontró el registro con id {id}",
                    Data = null
                });
            }

            return Ok(new ApiResponse<Ticket>
            {
                Success = true,
                Message = "OK",
                Data = ticket
            });
        }

        // POST: api/tickets
        //Creacion de tickets
        [HttpPost]
        public async Task<ActionResult<Ticket>> CreateTicket(TicketCreateDto dto)
        {
            
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Datos inválidos",
                    Data = null
                });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                    var ticket = new Ticket
                    {
                        Titulo = dto.Titulo,
                        Descripcion = dto.Descripcion,
                        IdTipo = dto.IdTipo,
                        IdAplicacion = dto.IdAplicacion,
                        IdPrioridad = dto.IdPrioridad,
                        IdEstado = dto.IdEstado,
                        CreadoPor = dto.CreadoPor,
                        AsignadoA = dto.AsignadoA

                    };

                    _context.Tickets.Add(ticket);
                    await _context.SaveChangesAsync();


                if (!string.IsNullOrEmpty(dto.Comentario))
                {
                    var comentario = new Comentario
                    {
                        IdTicket = ticket.Id,
                        Comentario1 = dto.Comentario,
                        CreadoPor = dto.CreadoPor
                    };

                    _context.Comentarios.Add(comentario);
                    await _context.SaveChangesAsync();
                }

                        await transaction.CommitAsync();

                        return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id },
                        new ApiResponse<Ticket>
                    {
                        Success = true,
                        Message = "Ticket creado correctamente",
                        Data = ticket
                    });
            }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();

                        return StatusCode(500, new ApiResponse<string>
                        {
                            Success = false,
                            Message = "Error al crear ticket",
                            Data = null
                        });
                    }
        }


        // PUT: api/tickets/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTicket(int id, TicketEstadosHistoricoDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var ticket = await _context.Tickets.FindAsync(id);

                    if (ticket == null)
                        return NotFound();

                //actualiza tabla ticket
                if (dto.IdEstado == 4 && ticket.IdEstado != 3)
                {

                    return BadRequest(new
                    {
                        success = false,
                        message = "Solo se puede cerrar el ticket cuando el estado anterior sea resuelto"
                    });

                }
                else
                {
                    ticket.IdEstado = dto.IdEstado;
                    ticket.AsignadoA = dto.AsignadoA;

                    _context.Tickets.Update(ticket);
                }

                    //actualiza tabla de comentario 
                    if (!string.IsNullOrEmpty(dto.Comentario))
                    {
                        var comentario = new Comentario
                        {

                            IdTicket = ticket.Id,
                            Comentario1 = dto.Comentario,
                            CreadoPor = dto.CreadoPor
                        };

                        _context.Comentarios.Add(comentario);
                    }

                    //actualiza estado si ha cambiado
                    if (dto.IdEstadoAnterior != dto.IdEstado)
                    {

                        var historial = new TicketEstadosHistorico
                        {
                            IdTicket = ticket.Id,
                            IdEstadoAnterior = ticket.IdEstado,
                            IdEstadoNuevo = dto.IdEstado,
                            CambiadoPor = dto.CreadoPor
                        };

                        _context.TicketEstadosHistoricos.Add(historial);

                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return Ok(new
                    {
                        success = true,
                        message = "Ticket actualizado correctamente"
                    });

            }

            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al actualizar ticket",
                    error = ex.Message
                });
            }


        }

        // DELETE: api/tickets/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id, TicketEstadosHistoricoDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var ticket = await _context.Tickets.FindAsync(id);

                if (ticket == null)
                    return NotFound();

                //actualiza tabla ticket
                        if (ticket.IdEstado == 3)
                        {

                            return BadRequest(new
                            {
                                success = false,
                                message = "Solo se puede cerrar el ticket cuando el estado actual sea resuelto"
                            });

                        }
                        else
                        {
                             ticket.IdEstado = 4;     
                            _context.Tickets.Update(ticket);
                        }

                        //Guarda el estado anterior en el historico
                        if (ticket.IdEstado == 3)
                        {

                            var historial = new TicketEstadosHistorico
                            {
                                IdTicket = ticket.Id,
                                IdEstadoAnterior = ticket.IdEstado,
                                IdEstadoNuevo = 4,
                                CambiadoPor = dto.CreadoPor
                            };

                            _context.TicketEstadosHistoricos.Add(historial);

                        }



                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = "Ticket cerrado correctamente"
                });

            }

            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al actualizar ticket",
                    error = ex.Message
                });
            }

        }


    }
}
