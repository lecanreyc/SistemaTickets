namespace SistemaTickets.Models.DTOs;
using System;
using System.Collections.Generic;

public partial class TicketCreateDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int IdTipo { get; set; }

    public int IdAplicacion { get; set; }

    public int IdPrioridad { get; set; }

    public int IdEstado { get; set; }

    public DateTime CreadoEn { get; set; }

    public DateTime ActualizadoEn { get; set; }

    public string CreadoPor { get; set; } = null!;

    public string? AsignadoA { get; set; }

    public string Comentario { get; set; }

}

