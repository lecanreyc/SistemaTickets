using System;
using System.Collections.Generic;

namespace SistemaTickets.Models;

public partial class Ticket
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

    public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();

    public virtual CatTipoAplicacion IdAplicacionNavigation { get; set; } = null!;

    public virtual CatTipoEstadoTicket IdEstadoNavigation { get; set; } = null!;

    public virtual CatTipoPrioridad IdPrioridadNavigation { get; set; } = null!;

    public virtual CatTipoTicket IdTipoNavigation { get; set; } = null!;

    public virtual ICollection<TicketEstadosHistorico> TicketEstadosHistoricos { get; set; } = new List<TicketEstadosHistorico>();
}
