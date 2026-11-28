namespace Observatorio.Domain.Dtos;

public class EixoResumoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int TotalClassificacoes { get; set; }
    public int RevisadasPorCurador { get; set; }
}
