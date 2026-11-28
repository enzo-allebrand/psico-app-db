namespace Observatorio.Web.Contracts;

public class CriarAnotacaoRequest
{
    public int PaginaId { get; set; }
    public string Trecho { get; set; } = string.Empty;
}
