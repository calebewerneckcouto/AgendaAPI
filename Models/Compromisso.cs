using System.ComponentModel.DataAnnotations;

namespace AgendaAPI.Models
{
    public class Compromisso
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição é obrigatória")]
        [StringLength(500, ErrorMessage = "A descrição não pode exceder 500 caracteres")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data e hora são obrigatórias")]
        public DateTime DataHora { get; set; }

        [Required(ErrorMessage = "O local é obrigatório")]
        [StringLength(200, ErrorMessage = "O local não pode exceder 200 caracteres")]
        public string Local { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "O contato não pode exceder 100 caracteres")]
        public string? Contato { get; set; }

        public bool Concluido { get; set; } = false;

        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataAtualizacao { get; set; }
    }
}