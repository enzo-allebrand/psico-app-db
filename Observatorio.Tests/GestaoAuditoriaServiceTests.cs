using Observatorio.Application.Services;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Tests;

public class GestaoAuditoriaServiceTests
{
    private readonly IGestaoAuditoriaRepository _gestaoRepository;
    private readonly GestaoAuditoriaService _service;

    public GestaoAuditoriaServiceTests()
    {
        _gestaoRepository = Substitute.For<IGestaoAuditoriaRepository>();
        _service = new GestaoAuditoriaService(_gestaoRepository);
    }

    [Fact]
    public async Task ObterResumoGestaoAsync_DeveConsolidarMetricasEContadores()
    {
        _gestaoRepository.ListarMetricasGestoraViewAsync()
            .Returns([new MetricaGestoraDto { Municipio = "Tres de Maio", TermoAgregado = "[termo oculto - sigilo]", TotalConsultas = 1, UsuariosDistintos = 1 }]);
        _gestaoRepository.ContarConsultasAtivasAsync().Returns(2);
        _gestaoRepository.ContarConsultasExpiradasAsync().Returns(1);

        var resumo = await _service.ObterResumoGestaoAsync();

        Assert.Single(resumo.Metricas);
        Assert.Equal(2, resumo.ConsultasAtivas);
        Assert.Equal(1, resumo.ConsultasExpiradas);
    }

    [Fact]
    public async Task ExecutarExpurgoConsultasVencidasAsync_DeveExecutarProcedureERetornarQuantidadeRemovida()
    {
        _gestaoRepository.ContarConsultasExpiradasAsync().Returns(3);

        var removidos = await _service.ExecutarExpurgoConsultasVencidasAsync();

        Assert.Equal(3, removidos);
        await _gestaoRepository.Received(1).ExecutarExpurgoConsultasVencidasProcedureAsync();
    }

    [Fact]
    public async Task VerificarSaudeBancoAsync_DeveRetornarStatusDoRepositorio()
    {
        _gestaoRepository.TestarConexaoAsync().Returns(true);

        var ok = await _service.VerificarSaudeBancoAsync();

        Assert.True(ok);
    }
}
