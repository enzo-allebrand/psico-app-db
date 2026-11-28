namespace Observatorio.Domain.Dtos;

public class CuradoriaPainelDto
{
    public IReadOnlyList<ClassificacaoDetalheDto> Classificacoes { get; set; } = [];
    public IReadOnlyList<EixoResumoDto> Eixos { get; set; } = [];
    public IReadOnlyList<PublicacaoResumoDto> Publicacoes { get; set; } = [];
}
