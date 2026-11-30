using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Application.Services;

public class LeiService : ILeiService
{
    private static readonly string[] SituacoesValidas = ["Em vigor", "Revogada", "Alterada", "A confirmar"];

    private readonly ILeiRepository _leiRepository;
    private readonly IAcervoRepository _acervoRepository;

    public LeiService(ILeiRepository leiRepository, IAcervoRepository acervoRepository)
    {
        _leiRepository = leiRepository;
        _acervoRepository = acervoRepository;
    }

    public async Task<LeisPainelDto> ObterPainelAsync(int? leiId = null)
    {
        var leis = await _leiRepository.ListarLeisAsync();
        var citacoes = await _leiRepository.ListarCitacoesAsync(leiId);
        var fontes = await _acervoRepository.ListarFontesAsync();
        var publicacoes = await _acervoRepository.ListarPublicacoesAsync();

        return new LeisPainelDto
        {
            Leis = leis,
            Citacoes = citacoes,
            Fontes = fontes,
            Publicacoes = publicacoes
        };
    }

    public Task<int> CriarLeiAsync(string numero, DateTime dataLei, string ementa, string situacaoVigencia, DateTime dataConferencia, int fonteId, int? publicacaoId)
    {
        if (string.IsNullOrWhiteSpace(numero))
        {
            throw new RegraNegocioException("Informe o número da norma.");
        }

        if (string.IsNullOrWhiteSpace(ementa))
        {
            throw new RegraNegocioException("Informe a ementa da norma.");
        }

        if (!SituacoesValidas.Contains(situacaoVigencia))
        {
            throw new RegraNegocioException("Situação de vigência inválida.");
        }

        if (fonteId <= 0)
        {
            throw new RegraNegocioException("Selecione a fonte oficial da norma.");
        }

        return _leiRepository.CriarLeiAsync(new Lei
        {
            Numero = numero.Trim(),
            DataLei = dataLei.Date,
            Ementa = ementa.Trim(),
            SituacaoVigencia = situacaoVigencia,
            DataConferencia = dataConferencia.Date,
            FonteId = fonteId,
            PublicacaoId = publicacaoId
        });
    }

    public Task AtualizarVigenciaAsync(int leiId, string situacaoVigencia, DateTime dataConferencia, int? publicacaoId)
    {
        if (!SituacoesValidas.Contains(situacaoVigencia))
        {
            throw new RegraNegocioException("Situação de vigência inválida.");
        }

        return _leiRepository.AtualizarVigenciaLeiAsync(leiId, situacaoVigencia, dataConferencia, publicacaoId);
    }
}
