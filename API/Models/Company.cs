namespace API.Models
{
    using System.ComponentModel.DataAnnotations;
    public class Company
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(14)] public string CnpjRaiz { get; set; } = default!;
        [MaxLength(255)] public string RazaoSocial { get; set; } = default!;
        public string? PorteId { get; set; }
        public string? PorteDescricao { get; set; }
        public string? NaturezaId { get; set; }
        public string? NaturezaDescricao { get; set; }
        public DateTime? AtualizadoEm { get; set; }

        // 1:1
        public Establishment? Estabelecimento { get; set; }

        // navegação
        public List<Partner> Socios { get; set; } = new();

        // Guarda o JSON integral para auditoria/debug
        public string RawJson { get; set; } = default!;

    }
}
