using Observatorio.Domain.DTO;

namespace Observatorio.Domain.Interfaces.Application;

public interface ILeiService
{
    Task<LeisPainelDto> ObterPainelAsync(int? leiId = null);
    Task<int> CriarLeiAsync(string numero, DateTime dataLei, string ementa, string situacaoVigencia, DateTime dataConferencia, int fonteId, int? publicacaoId);
    Task AtualizarVigenciaAsync(int leiId, string situacaoVigencia, DateTime dataConferencia, int? publicacaoId);
}
