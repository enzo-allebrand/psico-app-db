using Observatorio.Domain.Entities;

namespace Observatorio.Domain.Dtos;

public class EstudoResumoDto
{
    public IReadOnlyList<ListaLeitura> MinhasListas { get; set; } = [];
    public IReadOnlyList<ItemListaDetalheDto> ItensListas { get; set; } = [];
    public IReadOnlyList<AnotacaoDetalheDto> MinhasAnotacoes { get; set; } = [];
    public IReadOnlyList<MinhaConsultaDto> MinhasConsultas { get; set; } = [];
    public IReadOnlyList<PaginaSelecaoDto> PaginasDisponiveis { get; set; } = [];
}
