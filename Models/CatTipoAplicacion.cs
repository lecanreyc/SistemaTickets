using System;
using System.Collections.Generic;

namespace SistemaTickets.Models;

public partial class CatTipoAplicacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
