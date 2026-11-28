using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Dtos;

public class AcervoCatalogoDto
{
    public IReadOnlyList<PublicacaoResumoDto> Publicacoes { get; set; } = [];
    public IReadOnlyList<Categoria> Categorias { get; set; } = [];
    public IReadOnlyList<Fonte> Fontes { get; set; } = [];
    public IReadOnlyList<Obra> Obras { get; set; } = [];
}
