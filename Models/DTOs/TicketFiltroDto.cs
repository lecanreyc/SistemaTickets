namespace SistemaTickets.Models.DTOs
{
    public class TicketFiltroDto
    {

        public string? IdEstado { get; set; }
        public string? IdAplicacion { get; set; }
        public string? IdPrioridad { get; set; }

        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string? OrdenarPor { get; set; } = "CreadoEn";
        public string? Direccion { get; set; } = "desc"; // asc | desc

    }
}
