using Observatorio.Application.Services;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;

namespace Observatorio.Tests;

public class AcervoServiceTests
{
    private readonly IAcervoRepository _acervoRepository;
    private readonly IPdfTextExtractor _pdfExtractor;
    private readonly AcervoService _service;

    public AcervoServiceTests()
    {
        _acervoRepository = Substitute.For<IAcervoRepository>();
        _pdfExtractor = Substitute.For<IPdfTextExtractor>();
        _service = new AcervoService(_acervoRepository, _pdfExtractor);
    }

    [Fact]
    public async Task CriarPublicacaoAsync_DeveLancarExcecao_QuandoTituloVazio()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.CriarPublicacaoAsync("", "Referência", "https://crepop.cfp.org.br", null, null, 1, null, null, null, null, true));
    }

    [Fact]
    public async Task CriarPublicacaoAsync_DeveRetornarAviso_QuandoAnexoNaoEhPdf()
    {
        _acervoRepository
            .CriarPublicacaoAsync(Arg.Any<Publicacao>(), Arg.Any<IEnumerable<int>>())
            .Returns(10);

        var res = await _service.CriarPublicacaoAsync(
            "Guia CAPS",
            "Referência",
            "https://crepop.cfp.org.br/caps",
            DateTime.Today,
            DateTime.Today,
            1,
            null,
            [1],
            new byte[200],
            "documento.docx",
            true);

        Assert.Equal(10, res.PublicacaoId);
        Assert.True(res.PossuiAviso);
        _ = _acervoRepository.DidNotReceive()
            .RegistrarNovaVersaoProcedureAsync(Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<byte[]?>(), Arg.Any<DateTime>());
    }

    [Fact]
    public async Task CriarPublicacaoAsync_DeveRegistrarVersaoEIndexarPaginas_QuandoPdfValidoEExtrairAtivo()
    {
        var pdfBytes = new byte[512];
        var paginas = new List<PaginaExtraidaDto>
        {
            new() { NumeroArquivo = 1, NumeroImpresso = 1, Texto = "Texto pág 1" },
            new() { NumeroArquivo = 2, NumeroImpresso = 2, Texto = "Texto pág 2" }
        };

        _acervoRepository
            .CriarPublicacaoAsync(Arg.Any<Publicacao>(), Arg.Any<IEnumerable<int>>())
            .Returns(15);
        _acervoRepository
            .RegistrarNovaVersaoProcedureAsync(15, Arg.Any<DateTime>(), pdfBytes, Arg.Any<DateTime>())
            .Returns(99);
        _pdfExtractor.ExtrairPaginas(pdfBytes).Returns(paginas);
        _acervoRepository.IndexarPaginasLoteAsync(99, paginas).Returns(2);

        var res = await _service.CriarPublicacaoAsync(
            "Referência CRAS",
            "Referência Técnica",
            "https://crepop.cfp.org.br/cras",
            DateTime.Today,
            DateTime.Today,
            1,
            1,
            [1, 2],
            pdfBytes,
            "cras.pdf",
            true);

        Assert.Equal(15, res.PublicacaoId);
        Assert.False(res.PossuiAviso);
        Assert.Contains("2 página(s)", res.Mensagem);
        _pdfExtractor.Received(1).ExtrairPaginas(pdfBytes);
        _ = _acervoRepository.Received(1).IndexarPaginasLoteAsync(99, paginas);
    }

    [Fact]
    public async Task CriarVinculoEdicaoAsync_DeveLancarExcecao_QuandoPublicacoesForemIguais()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.CriarVinculoEdicaoAsync(3, 3));
        _ = _acervoRepository.DidNotReceive().CriarVinculoEdicaoAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<bool>());
    }

    [Fact]
    public async Task AnexarPdfVersaoAsync_DeveLancarExcecao_QuandoArquivoVazioOuInvalido()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.AnexarPdfVersaoAsync(1, DateTime.Today, [], "arquivo.pdf", true));

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.AnexarPdfVersaoAsync(1, DateTime.Today, new byte[200], "imagem.png", true));
    }

    [Fact]
    public async Task RegistrarNovaVersaoAsync_DeveExtrairEIndexarPaginas_QuandoPdfEnviado()
    {
        var pdfBytes = new byte[300];
        var paginas = new List<PaginaExtraidaDto> { new() { NumeroArquivo = 1, Texto = "Conteúdo" } };

        _acervoRepository
            .RegistrarNovaVersaoProcedureAsync(2, Arg.Any<DateTime>(), pdfBytes, Arg.Any<DateTime>())
            .Returns(12);
        _pdfExtractor.ExtrairPaginas(pdfBytes).Returns(paginas);
        _acervoRepository.IndexarPaginasLoteAsync(12, paginas).Returns(1);

        var res = await _service.RegistrarNovaVersaoAsync(2, DateTime.Today, DateTime.Today, pdfBytes, "edicao2.pdf", true);

        Assert.Equal(12, res.VersaoId);
        Assert.Equal(1, res.PaginasIndexadas);
    }

    [Theory]
    [InlineData(0, 1, "texto")]
    [InlineData(1, 0, "texto")]
    [InlineData(1, 1, "   ")]
    public async Task AdicionarPaginaAsync_DeveLancarExcecao_QuandoDadosInvalidos(int numArq, int numImp, string texto)
    {
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _service.AdicionarPaginaAsync(1, numArq, numImp, texto));
    }

    [Fact]
    public async Task ObterPdfValidoParaEntregaAsync_DeveRetornarNull_QuandoApenasPlaceholder()
    {
        _acervoRepository
            .ObterArquivoVersaoAsync(1)
            .Returns(new ArquivoDownloadDto { VersaoId = 1, Arquivo = [0x25, 0x50, 0x44, 0x46] });

        var doc = await _service.ObterPdfValidoParaEntregaAsync(1);

        Assert.Null(doc);
    }

    [Fact]
    public async Task ObterPdfValidoParaEntregaAsync_DeveRetornarArquivo_QuandoPdfReal()
    {
        var bytes = new byte[1024];
        _acervoRepository
            .ObterArquivoVersaoAsync(1)
            .Returns(new ArquivoDownloadDto { VersaoId = 1, PublicacaoTitulo = "CRAS", NumeroVersao = 2, Arquivo = bytes });

        var doc = await _service.ObterPdfValidoParaEntregaAsync(1);

        Assert.NotNull(doc);
        Assert.Equal(1024, doc.Arquivo!.Length);
    }
}
