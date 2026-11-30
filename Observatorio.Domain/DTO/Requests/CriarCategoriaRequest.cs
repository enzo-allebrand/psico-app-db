namespace Observatorio.Domain.DTO.Requests;

public class CriarCategoriaRequest
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
}
