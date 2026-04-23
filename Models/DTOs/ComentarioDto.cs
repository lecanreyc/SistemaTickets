using System;
using System.Collections.Generic;

namespace SistemaTickets.Models.DTOs;

public partial class ComentarioDto
{
    public int Id { get; set; }

    public int IdTicket { get; set; }

    public string Comentario1 { get; set; } = null!;

    public DateTime CreadoEn { get; set; }

    public string CreadoPor { get; set; } = null!;
}
