using API.Data;
using API.Dtos;
using API.Models;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;
using System.Net;
using System.Net.Http;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<CnpjDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));



static IAsyncPolicy<HttpResponseMessage> GetPolicy() =>
    HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

IAsyncPolicy<HttpResponseMessage> retryPolicy =
    HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == HttpStatusCode.TooManyRequests)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))
        );

builder.Services
    .AddHttpClient("CnpjWs")
    .AddPolicyHandler(retryPolicy);

var app = builder.Build();


app.MapGet("/cnpjs/{cnpj}", async (string cnpj, IHttpClientFactory httpFactory, IConfiguration cfg, CnpjDbContext db) =>
{
    cnpj = new string(cnpj.Where(char.IsDigit).ToArray());
    if (cnpj.Length != 14) return Results.BadRequest("CNPJ inválido (14 dígitos).");

    var mode = cfg["CnpjWs:Mode"] ?? "Public";
    var baseUrl = mode.Equals("Commercial", StringComparison.OrdinalIgnoreCase)
        ? cfg["CnpjWs:CommercialBaseUrl"]!
        : cfg["CnpjWs:PublicBaseUrl"]!;

    var token = cfg["CnpjWs:Token"];
    var url = $"{baseUrl.TrimEnd('/')}/cnpj/{cnpj}";
    var req = new HttpRequestMessage(HttpMethod.Get, url);

    if (mode.Equals("Commercial", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(token))
        req.Headers.Add("x_api_token", token);

    var client = httpFactory.CreateClient("CnpjWs");
    var httpRes = await client.SendAsync(req);

    if (httpRes.StatusCode == System.Net.HttpStatusCode.NotFound)
        return Results.NotFound("CNPJ não encontrado na base do CNPJ.ws.");

    if ((int)httpRes.StatusCode == 429)
        return Results.StatusCode(429);
    httpRes.EnsureSuccessStatusCode();

    var json = await httpRes.Content.ReadAsStringAsync();
    var dto = JsonSerializer.Deserialize<CnpjWsCompanyDto>(json, new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    });

    if (dto is null) return Results.Problem("Não foi possível desserializar a resposta.");


    var entity = await db.Companies
        .Include(c => c.Estabelecimento)
        .Include(c => c.Socios)
        .FirstOrDefaultAsync(c => c.CnpjRaiz == dto.cnpj_raiz);

    var novo = entity is null;
    entity ??= new Company { CnpjRaiz = dto.cnpj_raiz ?? "" };

    entity.RazaoSocial = dto.razao_social ?? "";
    entity.PorteId = dto.porte?.id;
    entity.PorteDescricao = dto.porte?.descricao;
    entity.NaturezaId = dto.natureza_juridica?.id;
    entity.NaturezaDescricao = dto.natureza_juridica?.descricao;
    entity.AtualizadoEm = dto.atualizado_em;
    entity.RawJson = json;


    var e = entity.Estabelecimento ?? new Establishment();
    var es = dto.estabelecimento;
    if (es is not null)
    {
        e.Cnpj = es.cnpj;
        e.NomeFantasia = es.nome_fantasia;
        e.SituacaoCadastral = es.situacao_cadastral;
        e.DataInicioAtividade = es.data_inicio_atividade;
        e.TipoLogradouro = es.tipo_logradouro;
        e.Logradouro = es.logradouro;
        e.Numero = es.numero;
        e.Bairro = es.bairro;
        e.Cep = es.cep;
        e.CidadeNome = es.cidade?.nome;
        e.EstadoSigla = es.estado?.sigla;
        e.CnaePrincipalId = es.atividade_principal?.id;
        e.CnaePrincipalDescricao = es.atividade_principal?.descricao;

        if (entity.Estabelecimento is null) entity.Estabelecimento = e;
    }


    entity.Socios.Clear();
    if (dto.socios is not null)
    {
        foreach (var s in dto.socios)
        {
            entity.Socios.Add(new Partner
            {
                Nome = s.nome,
                Tipo = s.tipo,
                DataEntrada = s.data_entrada,
                QualificacaoDescricao = s.qualificacao_socio?.descricao
            });
        }
    }

    if (novo) db.Companies.Add(entity);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        persisted = true,
        companyId = entity.Id,
        entity.CnpjRaiz,
        entity.RazaoSocial
    });
})
.WithName("ConsultarEGravarCnpj");


app.Run();