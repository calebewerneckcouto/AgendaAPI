namespace AgendaAPI.DTOs
{
    public class PaginacaoDTO
    {
        public int Pagina { get; set; } = 1;
        public int ItensPorPagina { get; set; } = 10;
    }
}