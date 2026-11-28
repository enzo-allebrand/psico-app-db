using Observatorio.Application.Interfaces;
using Observatorio.Domain.Dtos;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Application.Services;

public class CuradoriaService : ICuradoriaService
{
    private readonly ICuradoriaRepository _curadoriaRepository;
    private readonly IAcervoRepository _acervoRepository;

    public CuradoriaService(ICuradoriaRepository curadoriaRepository, IAcervoRepository acervoRepository)
    {
        _curadoriaRepository = curadoriaRepository;
        _acervoRepository = acervoRepository;
    }

    public async Task<CuradoriaPainelDto> ObterPainelAsync(string? filtroOrigem = null)
    {
        var classificacoes = await _curadoriaRepository.ListarClassificacoesAsync(filtroOrigem);
        var eixos = await _curadoriaRepository.ListarEixosResumoAsync();
        var publicacoes = await _acervoRepository.ListarPublicacoesAsync();

        return new CuradoriaPainelDto
        {
            Classificacoes = classificacoes,
            Eixos = eixos,
            Publicacoes = publicacoes
        };
    }

    public Task HomologarClassificacaoAsync(int classificacaoId, int curadorId)
    {
        if (classificacaoId <= 0 || curadorId <= 0)
        {
            throw new RegraNegocioException("Identificação inválida para homologação.");
        }

        return _curadoriaRepository.HomologarClassificacaoAsync(classificacaoId, curadorId);
    }

    public Task CriarClassificacaoAsync(int publicacaoId, int eixoId, string origem, int usuarioCuradorId)
    {
        if (publicacaoId <= 0 || eixoId <= 0)
        {
            throw new RegraNegocioException("Selecione uma publicação e um eixo temático válidos.");
        }

        var origemNormalizada = string.Equals(origem?.Trim(), "IA", StringComparison.OrdinalIgnoreCase)
            ? "IA"
            : string.Equals(origem?.Trim(), "Curador", StringComparison.OrdinalIgnoreCase)
                ? "Curador"
                : throw new RegraNegocioException("Origem de classificação inválida. Utilize 'Curador' ou 'IA'.");

        int? curadorId = origemNormalizada == "Curador" ? usuarioCuradorId : null;
        return _curadoriaRepository.CriarClassificacaoAsync(publicacaoId, eixoId, origemNormalizada, curadorId);
    }

    public Task ExcluirClassificacaoAsync(int classificacaoId) => _curadoriaRepository.ExcluirClassificacaoAsync(classificacaoId);

    public Task<int> CriarEixoAsync(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new RegraNegocioException("Informe o nome do eixo temático.");
        }

        return _curadoriaRepository.CriarEixoAsync(nome.Trim());
    }
}
