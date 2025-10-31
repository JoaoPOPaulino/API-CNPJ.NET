namespace API.Dtos
{
    public record CnpjWsCompanyDto(
         string? cnpj_raiz,
         string? razao_social,
         string? capital_social,
         string? responsavel_federativo,
         DateTime? atualizado_em,
         PorteDto? porte,
         NaturezaDto? natureza_juridica,
         QualificacaoDto? qualificacao_do_responsavel,
         List<SocioDto>? socios,
         SimplesDto? simples,
         EstabelecimentoDto? estabelecimento
     );

    public record PorteDto(string? id, string? descricao);
    public record NaturezaDto(string? id, string? descricao);
    public record QualificacaoDto(int? id, string? descricao);

    public record SocioDto(
        string? cpf_cnpj_socio,
        string? nome,
        string? tipo,
        DateTime? data_entrada,
        string? cpf_representante_legal,
        string? nome_representante,
        string? faixa_etaria,
        DateTime? atualizado_em,
        string? pais_id,
        QualificacaoDto? qualificacao_socio,
        string? qualificacao_representante
    );

    public record SimplesDto(
        string? simples,
        DateTime? data_opcao_simples,
        DateTime? data_exclusao_simples,
        string? mei,
        DateTime? data_opcao_mei,
        DateTime? data_exclusao_mei,
        DateTime? atualizado_em
    );

    public record EstabelecimentoDto(
        string? cnpj,
        AtividadeDto? atividade_principal,
        List<AtividadeDto>? atividades_secundarias,
        string? cnpj_raiz,
        string? cnpj_ordem,
        string? cnpj_digito_verificador,
        string? tipo,
        string? nome_fantasia,
        string? situacao_cadastral,
        DateTime? data_situacao_cadastral,
        DateTime? data_inicio_atividade,
        string? tipo_logradouro,
        string? logradouro,
        string? numero,
        string? complemento,
        string? bairro,
        string? cep,
        string? email,
        EstadoDto? estado,
        CidadeDto? cidade
    );

    public record AtividadeDto(string? id, string? descricao, string? secao, string? divisao,
        string? grupo, string? classe, string? subclasse);
    public record EstadoDto(int? id, string? nome, string? sigla, int? ibge_id);
    public record CidadeDto(int? id, string? nome, int? ibge_id, string? siafi_id);

}
