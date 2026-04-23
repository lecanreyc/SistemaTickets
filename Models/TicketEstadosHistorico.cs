using System;
using System.Collections.Generic;

namespace SistemaTickets.Models;

public partial class TicketEstadosHistorico
{
    public int Id { get; set; }

    public int IdTicket { get; set; }

    public int IdEstadoAnterior { get; set; }

    public int IdEstadoNuevo { get; set; }

    public DateTime? CambiadoEn { get; set; }

    public string? CambiadoPor { get; set; }

    public virtual CatTipoEstadoTicket IdEstadoAnteriorNavigation { get; set; } = null!;

    public virtual CatTipoEstadoTicket IdEstadoNuevoNavigation { get; set; } = null!;

    public virtual Ticket IdTicketNavigation { get; set; } = null!;
}
