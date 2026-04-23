using System;
using System.Collections.Generic;

namespace SistemaTickets.Models;

public partial class CatTipoEstadoTicket
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<TicketEstadosHistorico> TicketEstadosHistoricoIdEstadoAnteriorNavigations { get; set; } = new List<TicketEstadosHistorico>();

    public virtual ICollection<TicketEstadosHistorico> TicketEstadosHistoricoIdEstadoNuevoNavigations { get; set; } = new List<TicketEstadosHistorico>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
