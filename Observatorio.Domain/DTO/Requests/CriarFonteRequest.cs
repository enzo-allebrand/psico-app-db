namespace Observatorio.Domain.DTO.Requests;

public class CriarFonteRequest
{
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
}
