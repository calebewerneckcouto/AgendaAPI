using System;
using System.ComponentModel.DataAnnotations;

namespace AgendaAPI.DTOs
{
    public class CompromissoDTO
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public DateTime DataHora { get; set; }

        [Required]
        [StringLength(200)]
        public string Local { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Contato { get; set; }  // Tornado nullable

        public bool Concluido { get; set; }
    }

    public class CompromissoCriacaoDTO : CompromissoDTO { }

    public class CompromissoAtualizacaoDTO : CompromissoDTO { }

    public class CompromissoRespostaDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataHora { get; set; }
        public string Local { get; set; } = string.Empty;
        public string? Contato { get; set; }
        public bool Concluido { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}