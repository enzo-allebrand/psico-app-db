using Observatorio.Domain.DTO.Auth;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Application.Services;

public class BuscaService : IBuscaService
{
    private readonly IBuscaRepository _buscaRepository;

    public BuscaService(IBuscaRepository buscaRepository)
    {
        _buscaRepository = buscaRepository;
    }

    public async Task<BuscaRespostaDto> PesquisarAsync(AuthData auth, string termo, string finalidade, int prazoGuardaDias, bool incluirNaoVigentes)
    {
        if (string.IsNullOrWhiteSpace(termo))
        {
            throw new RegraNegocioException("Informe uma palavra ou expressão para pesquisar.");
        }

        if (string.IsNullOrWhiteSpace(finalidade))
        {
            throw new RegraNegocioException("Informe a finalidade da consulta.");
        }

        if (prazoGuardaDias < 1 || prazoGuardaDias > 365)
        {
            throw new RegraNegocioException("O prazo de retenção da consulta deve estar entre 1 e 365 dias.");
        }

        var (resultados, tempoMs) = await _buscaRepository.BuscarPaginasFtsAsync(auth.IdUsuario, termo.Trim(), finalidade.Trim(), prazoGuardaDias, incluirNaoVigentes);

        return new BuscaRespostaDto
        {
            Termo = termo.Trim(),
            TempoMs = tempoMs,
            Resultados = resultados
        };
    }
}
