using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Dtos;

public class PublicacaoDetalheCompletoDto
{
    public PublicacaoResumoDto Publicacao { get; set; } = new();
    public int? VersaoVigenteId { get; set; }
    public int? VersaoVisualizadaId { get; set; }
    public IReadOnlyList<VersaoResumoDto> Versoes { get; set; } = [];
    public IReadOnlyList<Pagina> Paginas { get; set; } = [];
    public IReadOnlyList<VinculoEdicaoDto> VinculosEdicao { get; set; } = [];
    public IReadOnlyList<Categoria> TodasCategorias { get; set; } = [];
    public IReadOnlyList<int> CategoriasSelecionadas { get; set; } = [];
}
