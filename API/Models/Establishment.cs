namespace API.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    public class Establishment
    {
        [Key] public int Id { get; set; }
        [ForeignKey(nameof(Company))] public int CompanyId { get; set; }
        public Company Company { get; set; } = default!;

        [MaxLength(14)] public string? Cnpj { get; set; }
        [MaxLength(255)] public string? NomeFantasia { get; set; }
        public string? SituacaoCadastral { get; set; }
        public DateTime? DataInicioAtividade { get; set; }

        public string? TipoLogradouro { get; set; }
        public string? Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cep { get; set; }
        public string? CidadeNome { get; set; }
        public string? EstadoSigla { get; set; }

        public string? CnaePrincipalId { get; set; }
        public string? CnaePrincipalDescricao { get; set; }
    }
}
