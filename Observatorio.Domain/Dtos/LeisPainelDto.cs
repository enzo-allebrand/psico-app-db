using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Dtos;

public class LeisPainelDto
{
    public IReadOnlyList<LeiResumoDto> Leis { get; set; } = [];
    public IReadOnlyList<CitacaoLeiDetalheDto> Citacoes { get; set; } = [];
    public IReadOnlyList<Fonte> Fontes { get; set; } = [];
    public IReadOnlyList<PublicacaoResumoDto> Publicacoes { get; set; } = [];
}
