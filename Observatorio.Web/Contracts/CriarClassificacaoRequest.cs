namespace Observatorio.Web.Contracts;

public class CriarClassificacaoRequest
{
    public int PublicacaoId { get; set; }
    public int EixoId { get; set; }
    public string Origem { get; set; } = "Curador";
}
