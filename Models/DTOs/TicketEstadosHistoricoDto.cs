namespace SistemaTickets.Models.DTOs;

public partial class TicketEstadosHistoricoDto
{
    public int IdEstado { get; set; }
    public string? AsignadoA { get; set; }
    public int IdEstadoAnterior { get; set; }
    public int IdAsignado { get; set; }
    public string Comentario { get; set; }

    public string CreadoPor { get; set; }

    

}
