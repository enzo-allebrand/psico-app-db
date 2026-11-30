namespace Observatorio.Domain.DTO.Requests;

public class BuscaRequest
{
    public string Termo { get; set; } = string.Empty;
    public string Finalidade { get; set; } = string.Empty;
    public int PrazoGuardaDias { get; set; } = 30;
    public bool IncluirNaoVigentes { get; set; }
}
