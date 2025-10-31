namespace API.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Partner
    {
        [Key] public int Id { get; set; }
        [ForeignKey(nameof(Company))] public int CompanyId { get; set; }
        public Company Company { get; set; } = default!;

        [MaxLength(200)] public string? Nome { get; set; }
        [MaxLength(30)] public string? Tipo { get; set; }
        public DateTime? DataEntrada { get; set; }
        public string? QualificacaoDescricao { get; set; }
    }

}
