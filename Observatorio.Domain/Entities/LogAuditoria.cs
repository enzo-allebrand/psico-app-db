namespace Observatorio.Domain.Entities;

public class LogAuditoria
{
    public int IdLog { get; set; }
    public string Tabela { get; set; } = string.Empty;
    public int? IdRegistro { get; set; }
    public string Operacao { get; set; } = string.Empty;
    public string? DadosAntigos { get; set; }
    public string? DadosNovos { get; set; }
    public DateTimeOffset Quando { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string Aplicacao { get; set; } = string.Empty;
}
