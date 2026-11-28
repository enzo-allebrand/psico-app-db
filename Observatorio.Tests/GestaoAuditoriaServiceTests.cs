using Moq;
using Observatorio.Application.Interfaces;
using Observatorio.Application.Services;
using Observatorio.Domain.Dtos;

namespace Observatorio.Tests;

public class GestaoAuditoriaServiceTests
{
    private readonly Mock<IGestaoAuditoriaRepository> _gestaoRepoMock;
    private readonly GestaoAuditoriaService _service;

    public GestaoAuditoriaServiceTests()
    {
        _gestaoRepoMock = new Mock<IGestaoAuditoriaRepository>();
        _service = new GestaoAuditoriaService(_gestaoRepoMock.Object);
    }

    [Fact]
    public async Task ObterResumoGestaoAsync_DeveConsolidarMetricasEContadores()
    {
        _gestaoRepoMock.Setup(r => r.ListarMetricasGestoraViewAsync())
            .ReturnsAsync([new MetricaGestoraDto { Municipio = "Tres de Maio", TermoAgregado = "[termo oculto - sigilo]", TotalConsultas = 1, UsuariosDistintos = 1 }]);
        _gestaoRepoMock.Setup(r => r.ContarConsultasAtivasAsync()).ReturnsAsync(2);
        _gestaoRepoMock.Setup(r => r.ContarConsultasExpiradasAsync()).ReturnsAsync(1);

        var resumo = await _service.ObterResumoGestaoAsync();

        Assert.Single(resumo.Metricas);
        Assert.Equal(2, resumo.ConsultasAtivas);
        Assert.Equal(1, resumo.ConsultasExpiradas);
    }

    [Fact]
    public async Task ExecutarExpurgoConsultasVencidasAsync_DeveExecutarProcedureERetornarQuantidadeRemovida()
    {
        _gestaoRepoMock.Setup(r => r.ContarConsultasExpiradasAsync()).ReturnsAsync(3);

        var removidos = await _service.ExecutarExpurgoConsultasVencidasAsync();

        Assert.Equal(3, removidos);
        _gestaoRepoMock.Verify(r => r.ExecutarExpurgoConsultasVencidasProcedureAsync(), Times.Once);
    }

    [Fact]
    public async Task VerificarSaudeBancoAsync_DeveRetornarStatusDoRepositorio()
    {
        _gestaoRepoMock.Setup(r => r.TestarConexaoAsync()).ReturnsAsync(true);

        var ok = await _service.VerificarSaudeBancoAsync();

        Assert.True(ok);
    }
}
