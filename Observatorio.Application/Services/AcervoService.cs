using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Application.Services;

public class AcervoService : IAcervoService
{
    private static readonly byte[] PlaceholderPdfHeader = [0x25, 0x50, 0x44, 0x46];

    private readonly IAcervoRepository _acervoRepository;
    private readonly IPdfTextExtractor _pdfTextExtractor;

    public AcervoService(IAcervoRepository acervoRepository, IPdfTextExtractor pdfTextExtractor)
    {
        _acervoRepository = acervoRepository;
        _pdfTextExtractor = pdfTextExtractor;
    }

    public async Task<DashboardPaginaDto> ObterDashboardAsync()
    {
        var resumo = await _acervoRepository.ObterDashboardResumoAsync();
        var vinculos = await _acervoRepository.ListarVinculosEdicaoAsync();

        return new DashboardPaginaDto
        {
            Resumo = resumo,
            VinculosEdicao = vinculos
        };
    }

    public async Task<AcervoCatalogoDto> ObterCatalogoAsync(int? categoriaId = null, bool apenasSemCategoria = false, string? filtroTitulo = null)
    {
        var publicacoes = await _acervoRepository.ListarPublicacoesAsync(categoriaId, apenasSemCategoria, filtroTitulo);
        var categorias = await _acervoRepository.ListarCategoriasAsync();
        var fontes = await _acervoRepository.ListarFontesAsync();
        var obras = await _acervoRepository.ListarObrasAsync();

        return new AcervoCatalogoDto
        {
            Publicacoes = publicacoes,
            Categorias = categorias,
            Fontes = fontes,
            Obras = obras
        };
    }

    public async Task<PublicacaoDetalheCompletoDto?> ObterDetalhePublicacaoAsync(int publicacaoId, int? versaoId = null)
    {
        var publicacao = await _acervoRepository.ObterPublicacaoResumoAsync(publicacaoId);
        if (publicacao is null)
        {
            return null;
        }

        var versaoVigenteId = await _acervoRepository.ObterVersaoVigenteFuncaoAsync(publicacaoId);
        var versoes = await _acervoRepository.ListarVersoesAsync(publicacaoId);
        var vinculos = await _acervoRepository.ListarVinculosEdicaoAsync(publicacaoId);
        var todasCategorias = await _acervoRepository.ListarCategoriasAsync();
        var categoriasSelecionadas = await _acervoRepository.ListarCategoriasIdsDaPublicacaoAsync(publicacaoId);

        var versaoVisualizadaId = versaoId ?? versaoVigenteId ?? versoes.FirstOrDefault()?.Id;
        IReadOnlyList<Pagina> paginas = [];
        if (versaoVisualizadaId.HasValue)
        {
            paginas = await _acervoRepository.ListarPaginasVersaoAsync(versaoVisualizadaId.Value, 400);
        }

        return new PublicacaoDetalheCompletoDto
        {
            Publicacao = publicacao,
            VersaoVigenteId = versaoVigenteId,
            VersaoVisualizadaId = versaoVisualizadaId,
            Versoes = versoes,
            Paginas = paginas,
            VinculosEdicao = vinculos,
            TodasCategorias = todasCategorias,
            CategoriasSelecionadas = categoriasSelecionadas
        };
    }

    public async Task<CriarPublicacaoResultadoDto> CriarPublicacaoAsync(string titulo, string tipo, string endereco, DateTime? dataSite, DateTime? dataObra, int fonteId, int? obraId, IEnumerable<int>? categoriaIds, byte[]? pdfBytes, string? pdfNomeArquivo, bool extrairPaginas)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new RegraNegocioException("Informe o título da publicação.");
        }

        if (string.IsNullOrWhiteSpace(tipo))
        {
            throw new RegraNegocioException("Informe o tipo documental da publicação.");
        }

        if (string.IsNullOrWhiteSpace(endereco))
        {
            throw new RegraNegocioException("Informe o endereço oficial da publicação.");
        }

        if (fonteId <= 0)
        {
            throw new RegraNegocioException("Selecione a fonte emissora da publicação.");
        }

        var id = await _acervoRepository.CriarPublicacaoAsync(new Publicacao
        {
            Titulo = titulo.Trim(),
            Tipo = tipo.Trim(),
            Endereco = endereco.Trim(),
            DataSite = dataSite,
            DataObra = dataObra,
            FonteId = fonteId,
            ObraId = obraId
        }, categoriaIds ?? []);

        if (pdfBytes is null || pdfBytes.Length == 0)
        {
            return new CriarPublicacaoResultadoDto
            {
                PublicacaoId = id,
                Mensagem = "Publicação cadastrada com sucesso no acervo."
            };
        }

        if (!EhArquivoPdf(pdfNomeArquivo))
        {
            return new CriarPublicacaoResultadoDto
            {
                PublicacaoId = id,
                PossuiAviso = true,
                Mensagem = "Publicação criada, mas o arquivo enviado foi ignorado por não ser um PDF."
            };
        }

        var dataPub = dataSite ?? dataObra ?? DateTime.Today;
        var versaoId = await _acervoRepository.RegistrarNovaVersaoProcedureAsync(id, dataPub, pdfBytes, DateTime.Today);

        if (extrairPaginas)
        {
            var paginas = _pdfTextExtractor.ExtrairPaginas(pdfBytes);
            var indexadas = await _acervoRepository.IndexarPaginasLoteAsync(versaoId, paginas);
            return new CriarPublicacaoResultadoDto
            {
                PublicacaoId = id,
                Mensagem = $"Publicação cadastrada com PDF anexado e {indexadas} página(s) indexada(s) para pesquisa."
            };
        }

        return new CriarPublicacaoResultadoDto
        {
            PublicacaoId = id,
            Mensagem = "Publicação cadastrada com o arquivo PDF anexado."
        };
    }

    public Task<int> CriarFonteAsync(string nome, string tipo, string endereco)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(tipo) || string.IsNullOrWhiteSpace(endereco))
        {
            throw new RegraNegocioException("Preencha nome, tipo e endereço oficial da fonte.");
        }

        return _acervoRepository.CriarFonteAsync(new Fonte
        {
            Nome = nome.Trim(),
            Tipo = tipo.Trim(),
            Endereco = endereco.Trim()
        });
    }

    public Task<int> CriarCategoriaAsync(string nome, string? descricao)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new RegraNegocioException("Informe o nome da categoria.");
        }

        return _acervoRepository.CriarCategoriaAsync(new Categoria
        {
            Nome = nome.Trim(),
            Descricao = descricao?.Trim()
        });
    }

    public Task CriarVinculoEdicaoAsync(int publicacaoAntigaId, int publicacaoRecenteId)
    {
        if (publicacaoAntigaId <= 0 || publicacaoRecenteId <= 0)
        {
            throw new RegraNegocioException("Selecione a edição anterior e a edição mais recente.");
        }

        if (publicacaoAntigaId == publicacaoRecenteId)
        {
            throw new RegraNegocioException("Selecione duas publicações diferentes para vincular edições.");
        }

        return _acervoRepository.CriarVinculoEdicaoAsync(publicacaoAntigaId, publicacaoRecenteId, true);
    }

    public Task AtualizarCategoriasPublicacaoAsync(int publicacaoId, IEnumerable<int>? categoriaIds) => _acervoRepository.AtualizarCategoriasPublicacaoAsync(publicacaoId, categoriaIds ?? []);

    public async Task<UploadPdfResultadoDto> RegistrarNovaVersaoAsync(int publicacaoId, DateTime dataPublicacao, DateTime dataConferencia, byte[]? pdfBytes, string? pdfNomeArquivo, bool extrairPaginas)
    {
        byte[] bytes = PlaceholderPdfHeader;
        var possuiPdfReal = false;

        if (pdfBytes is not null && pdfBytes.Length > 0)
        {
            if (!EhArquivoPdf(pdfNomeArquivo))
            {
                throw new RegraNegocioException("Selecione um arquivo no formato PDF (.pdf).");
            }

            bytes = pdfBytes;
            possuiPdfReal = true;
        }

        var novaVersaoId = await _acervoRepository.RegistrarNovaVersaoProcedureAsync(publicacaoId, dataPublicacao, bytes, dataConferencia);

        if (possuiPdfReal && extrairPaginas)
        {
            var paginas = _pdfTextExtractor.ExtrairPaginas(bytes);
            var totalIndexadas = await _acervoRepository.IndexarPaginasLoteAsync(novaVersaoId, paginas);
            return new UploadPdfResultadoDto
            {
                VersaoId = novaVersaoId,
                PaginasIndexadas = totalIndexadas,
                Mensagem = $"Nova versão publicada com PDF armazenado e {totalIndexadas} página(s) pesquisável(is) extraída(s) automaticamente."
            };
        }

        return new UploadPdfResultadoDto
        {
            VersaoId = novaVersaoId,
            PaginasIndexadas = 0,
            Mensagem = "Nova versão publicada com sucesso. A versão anterior foi mantida no histórico arquivado."
        };
    }

    public async Task<UploadPdfResultadoDto> AnexarPdfVersaoAsync(int versaoId, DateTime dataConferencia, byte[]? pdfBytes, string? pdfNomeArquivo, bool extrairPaginas)
    {
        if (pdfBytes is null || pdfBytes.Length == 0)
        {
            throw new RegraNegocioException("Selecione um arquivo PDF para enviar.");
        }

        if (!EhArquivoPdf(pdfNomeArquivo))
        {
            throw new RegraNegocioException("Somente arquivos no formato PDF (.pdf) são aceitos.");
        }

        await _acervoRepository.AtualizarArquivoVersaoAsync(versaoId, pdfBytes, dataConferencia);

        if (extrairPaginas)
        {
            var paginas = _pdfTextExtractor.ExtrairPaginas(pdfBytes);
            var totalIndexadas = await _acervoRepository.IndexarPaginasLoteAsync(versaoId, paginas);
            return new UploadPdfResultadoDto
            {
                VersaoId = versaoId,
                PaginasIndexadas = totalIndexadas,
                Mensagem = $"PDF anexado à versão com sucesso ({totalIndexadas} página(s) com texto extraído e indexado)."
            };
        }

        return new UploadPdfResultadoDto
        {
            VersaoId = versaoId,
            PaginasIndexadas = 0,
            Mensagem = "Arquivo PDF anexado à versão com sucesso."
        };
    }

    public Task TentarExcluirVersaoAsync(int versaoId) => _acervoRepository.TentarExcluirVersaoAsync(versaoId);

    public Task<int> AdicionarPaginaAsync(int versaoId, int numeroArquivo, int? numeroImpresso, string texto)
    {
        if (numeroArquivo <= 0)
        {
            throw new RegraNegocioException("O número da página no PDF deve ser maior que zero.");
        }

        if (numeroImpresso.HasValue && numeroImpresso.Value <= 0)
        {
            throw new RegraNegocioException("O número impresso da página deve ser maior que zero.");
        }

        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new RegraNegocioException("Informe o texto extraído da página.");
        }

        return _acervoRepository.AdicionarPaginaAsync(new Pagina
        {
            VersaoId = versaoId,
            NumeroArquivo = numeroArquivo,
            NumeroImpresso = numeroImpresso,
            Texto = texto.Trim()
        });
    }

    public async Task<ArquivoDownloadDto?> ObterPdfValidoParaEntregaAsync(int versaoId)
    {
        var doc = await _acervoRepository.ObterArquivoVersaoAsync(versaoId);
        if (doc?.Arquivo is null || doc.Arquivo.Length <= 100)
        {
            return null;
        }

        return doc;
    }

    private static bool EhArquivoPdf(string? nomeArquivo)
    {
        return !string.IsNullOrWhiteSpace(nomeArquivo) && nomeArquivo.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
    }
}
