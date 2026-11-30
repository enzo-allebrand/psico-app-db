using Dapper;
using Observatorio.Common;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;
using Observatorio.Persistence.Data;

namespace Observatorio.Persistence.Repositories;

public class AcervoRepository : IAcervoRepository
{
    private readonly IDbSessionFactory _db;

    public AcervoRepository(IDbSessionFactory db)
    {
        _db = db;
    }

    public Task<DashboardResumoDto> ObterDashboardResumoAsync()
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.QuerySingleAsync<DashboardResumoDto>(
                """
                SELECT
                    (SELECT COUNT(*) FROM publicacao) AS total_publicacoes,
                    (SELECT COUNT(*) FROM versaoarquivo) AS total_versoes,
                    (SELECT COUNT(*) FROM pagina) AS total_paginas,
                    (SELECT COUNT(*) FROM categoria) AS total_categorias,
                    (SELECT COUNT(*) FROM publicacao p
                      WHERE NOT EXISTS (SELECT 1 FROM pertence pt WHERE pt.fk_publicacao_id = p.id)) AS publicacoes_sem_categoria,
                    (SELECT COUNT(*) FROM classificacao WHERE origem = 'IA' AND curador_id IS NULL) AS classificacoes_ia_pendentes,
                    (SELECT COUNT(*) FROM classificacao WHERE origem = 'Curador') AS classificacoes_curador,
                    (SELECT COUNT(*) FROM lei) AS total_leis_citadas,
                    (SELECT COUNT(*) FROM lei WHERE publicacao_id IS NULL) AS leis_fora_do_acervo,
                    (SELECT COUNT(*) FROM consulta
                      WHERE data_hora + make_interval(days => prazo_guarda_dias) < now()) AS consultas_expiradas,
                    (SELECT COUNT(*) FROM log_auditoria) AS total_logs_auditoria
                """,
                transaction: tx));
    }

    public Task<IReadOnlyList<PublicacaoResumoDto>> ListarPublicacoesAsync(int? categoriaId = null, bool apenasSemCategoria = false, string? filtroTitulo = null)
    {
        return _db.ExecuteAsync<IReadOnlyList<PublicacaoResumoDto>>(async (conn, tx) =>
            (await conn.QueryAsync<PublicacaoResumoDto>(
                """
                SELECT
                    p.id,
                    p.titulo,
                    p.tipo,
                    p.endereco,
                    p.data_site,
                    p.data_obra,
                    f.nome AS fonte_nome,
                    o.titulo AS obra_titulo,
                    versao_vigente(p.id) AS versao_vigente_id,
                    vv.numero_versao AS numero_versao_vigente,
                    vv.data_conferencia,
                    COUNT(DISTINCT pt.fk_categoria_id) AS qtd_categorias,
                    COALESCE(STRING_AGG(DISTINCT cat.nome, ', ' ORDER BY cat.nome), '') AS categorias,
                    (SELECT COUNT(*) FROM pagina pg WHERE pg.versao_id = vv.id) AS qtd_paginas_vigentes,
                    EXISTS (
                        SELECT 1 FROM vinculoedicao ve
                        WHERE ve.publicacao_antiga_id = p.id
                          AND ve.mais_recente = true
                    ) AS possui_edicao_mais_recente
                FROM publicacao p
                JOIN fonte f ON f.id = p.fonte_id
                LEFT JOIN obra o ON o.id = p.obra_id
                LEFT JOIN versaoarquivo vv ON vv.id = versao_vigente(p.id)
                LEFT JOIN pertence pt ON pt.fk_publicacao_id = p.id
                LEFT JOIN categoria cat ON cat.id = pt.fk_categoria_id
                WHERE (@CategoriaId IS NULL OR EXISTS (
                        SELECT 1 FROM pertence pt2
                        WHERE pt2.fk_publicacao_id = p.id
                          AND pt2.fk_categoria_id = @CategoriaId
                      ))
                  AND (@ApenasSemCategoria = false OR NOT EXISTS (
                        SELECT 1 FROM pertence pt3
                        WHERE pt3.fk_publicacao_id = p.id
                      ))
                  AND (@FiltroTitulo IS NULL OR @FiltroTitulo = '' OR p.titulo ILIKE '%' || @FiltroTitulo || '%' ESCAPE '\')
                GROUP BY p.id, p.titulo, p.tipo, p.endereco, p.data_site, p.data_obra,
                         f.nome, o.titulo, vv.id, vv.numero_versao, vv.data_conferencia
                ORDER BY p.id
                """,
                new { CategoriaId = categoriaId, ApenasSemCategoria = apenasSemCategoria, FiltroTitulo = SqlSeguro.EscaparLike(filtroTitulo?.Trim()) },
                transaction: tx)).ToList());
    }

    public Task<PublicacaoResumoDto?> ObterPublicacaoResumoAsync(int publicacaoId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.QuerySingleOrDefaultAsync<PublicacaoResumoDto>(
                """
                SELECT
                    p.id,
                    p.titulo,
                    p.tipo,
                    p.endereco,
                    p.data_site,
                    p.data_obra,
                    f.nome AS fonte_nome,
                    o.titulo AS obra_titulo,
                    versao_vigente(p.id) AS versao_vigente_id,
                    vv.numero_versao AS numero_versao_vigente,
                    vv.data_conferencia,
                    COUNT(DISTINCT pt.fk_categoria_id) AS qtd_categorias,
                    COALESCE(STRING_AGG(DISTINCT cat.nome, ', ' ORDER BY cat.nome), '') AS categorias,
                    (SELECT COUNT(*) FROM pagina pg WHERE pg.versao_id = vv.id) AS qtd_paginas_vigentes,
                    EXISTS (
                        SELECT 1 FROM vinculoedicao ve
                        WHERE ve.publicacao_antiga_id = p.id
                          AND ve.mais_recente = true
                    ) AS possui_edicao_mais_recente
                FROM publicacao p
                JOIN fonte f ON f.id = p.fonte_id
                LEFT JOIN obra o ON o.id = p.obra_id
                LEFT JOIN versaoarquivo vv ON vv.id = versao_vigente(p.id)
                LEFT JOIN pertence pt ON pt.fk_publicacao_id = p.id
                LEFT JOIN categoria cat ON cat.id = pt.fk_categoria_id
                WHERE p.id = @PublicacaoId
                GROUP BY p.id, p.titulo, p.tipo, p.endereco, p.data_site, p.data_obra,
                         f.nome, o.titulo, vv.id, vv.numero_versao, vv.data_conferencia
                """,
                new { PublicacaoId = publicacaoId },
                transaction: tx));
    }

    public Task<int?> ObterVersaoVigenteFuncaoAsync(int publicacaoId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int?>(
                "SELECT versao_vigente(@PublicacaoId);",
                new { PublicacaoId = publicacaoId },
                transaction: tx));
    }

    public Task<IReadOnlyList<VersaoResumoDto>> ListarVersoesAsync(int publicacaoId)
    {
        return _db.ExecuteAsync<IReadOnlyList<VersaoResumoDto>>(async (conn, tx) =>
            (await conn.QueryAsync<VersaoResumoDto>(
                """
                SELECT
                    v.id,
                    v.publicacao_id,
                    v.numero_versao,
                    v.data_publicacao,
                    v.vigente,
                    v.data_conferencia,
                    (v.arquivo IS NOT NULL AND octet_length(v.arquivo) > 0) AS tem_arquivo,
                    COALESCE(octet_length(v.arquivo), 0) AS tamanho_arquivo_bytes,
                    COUNT(pg.id) AS qtd_paginas
                FROM versaoarquivo v
                LEFT JOIN pagina pg ON pg.versao_id = v.id
                WHERE v.publicacao_id = @PublicacaoId
                GROUP BY v.id, v.publicacao_id, v.numero_versao, v.data_publicacao,
                         v.vigente, v.data_conferencia, v.arquivo
                ORDER BY v.numero_versao DESC
                """,
                new { PublicacaoId = publicacaoId },
                transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<Pagina>> ListarPaginasVersaoAsync(int versaoId, int limite = 50)
    {
        return _db.ExecuteAsync<IReadOnlyList<Pagina>>(async (conn, tx) =>
            (await conn.QueryAsync<Pagina>(
                """
                SELECT id, versao_id, numero_arquivo, numero_impresso, texto
                FROM pagina
                WHERE versao_id = @VersaoId
                ORDER BY numero_arquivo
                LIMIT @Limite
                """,
                new { VersaoId = versaoId, Limite = SqlSeguro.Limitar(limite, 1, 500) },
                transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<PaginaSelecaoDto>> ListarPaginasParaSelecaoAsync(int limite = 60)
    {
        return _db.ExecuteAsync<IReadOnlyList<PaginaSelecaoDto>>(async (conn, tx) =>
            (await conn.QueryAsync<PaginaSelecaoDto>(
                """
                SELECT
                    pg.id AS pagina_id,
                    p.titulo AS publicacao_titulo,
                    v.numero_versao,
                    pg.numero_arquivo,
                    pg.numero_impresso
                FROM pagina pg
                JOIN versaoarquivo v ON v.id = pg.versao_id
                JOIN publicacao p    ON p.id = v.publicacao_id
                WHERE v.vigente = true
                  AND pg.numero_arquivo < 1000
                ORDER BY p.titulo, pg.numero_arquivo
                LIMIT @Limite
                """,
                new { Limite = SqlSeguro.Limitar(limite, 1, 500) },
                transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<VinculoEdicaoDto>> ListarVinculosEdicaoAsync(int? publicacaoId = null)
    {
        return _db.ExecuteAsync<IReadOnlyList<VinculoEdicaoDto>>(async (conn, tx) =>
            (await conn.QueryAsync<VinculoEdicaoDto>(
                """
                SELECT
                    ve.id,
                    ve.publicacao_antiga_id,
                    pa.titulo AS publicacao_antiga_titulo,
                    ve.publicacao_recente_id,
                    pr.titulo AS publicacao_recente_titulo,
                    ve.mais_recente,
                    o.titulo AS obra_titulo
                FROM vinculoedicao ve
                JOIN publicacao pa ON pa.id = ve.publicacao_antiga_id
                JOIN publicacao pr ON pr.id = ve.publicacao_recente_id
                LEFT JOIN obra o ON o.id = pr.obra_id
                WHERE (@PublicacaoId IS NULL
                    OR ve.publicacao_antiga_id = @PublicacaoId
                    OR ve.publicacao_recente_id = @PublicacaoId)
                ORDER BY ve.id
                """,
                new { PublicacaoId = publicacaoId },
                transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<Fonte>> ListarFontesAsync()
    {
        return _db.ExecuteAsync<IReadOnlyList<Fonte>>(async (conn, tx) =>
            (await conn.QueryAsync<Fonte>("SELECT id, nome, tipo, endereco FROM fonte ORDER BY nome", transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<Obra>> ListarObrasAsync()
    {
        return _db.ExecuteAsync<IReadOnlyList<Obra>>(async (conn, tx) =>
            (await conn.QueryAsync<Obra>("SELECT id, titulo, descricao FROM obra ORDER BY titulo", transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<Categoria>> ListarCategoriasAsync()
    {
        return _db.ExecuteAsync<IReadOnlyList<Categoria>>(async (conn, tx) =>
            (await conn.QueryAsync<Categoria>("SELECT id, nome, descricao FROM categoria ORDER BY nome", transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<int>> ListarCategoriasIdsDaPublicacaoAsync(int publicacaoId)
    {
        return _db.ExecuteAsync<IReadOnlyList<int>>(async (conn, tx) =>
            (await conn.QueryAsync<int>(
                "SELECT fk_categoria_id FROM pertence WHERE fk_publicacao_id = @PublicacaoId",
                new { PublicacaoId = publicacaoId },
                transaction: tx)).ToList());
    }

    public Task<int> CriarFonteAsync(Fonte fonte)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO fonte (nome, tipo, endereco)
                VALUES (@Nome, @Tipo, @Endereco)
                RETURNING id
                """,
                fonte,
                transaction: tx));
    }

    public Task<int> CriarObraAsync(Obra obra)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO obra (titulo, descricao)
                VALUES (@Titulo, @Descricao)
                RETURNING id
                """,
                obra,
                transaction: tx));
    }

    public Task<int> CriarCategoriaAsync(Categoria categoria)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO categoria (nome, descricao)
                VALUES (@Nome, @Descricao)
                RETURNING id
                """,
                categoria,
                transaction: tx));
    }

    public Task<int> CriarPublicacaoAsync(Publicacao publicacao, IEnumerable<int> categoriaIds)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
        {
            var id = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO publicacao (titulo, tipo, endereco, data_site, data_obra, fonte_id, obra_id)
                VALUES (@Titulo, @Tipo, @Endereco, @DataSite, @DataObra, @FonteId, @ObraId)
                RETURNING id
                """,
                publicacao,
                transaction: tx);

            foreach (var catId in categoriaIds.Distinct())
            {
                await conn.ExecuteAsync(
                    """
                    INSERT INTO pertence (fk_categoria_id, fk_publicacao_id)
                    VALUES (@CatId, @PubId)
                    ON CONFLICT DO NOTHING
                    """,
                    new { CatId = catId, PubId = id },
                    transaction: tx);
            }

            return id;
        });
    }

    public Task AtualizarCategoriasPublicacaoAsync(int publicacaoId, IEnumerable<int> categoriaIds)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
        {
            await conn.ExecuteAsync(
                "DELETE FROM pertence WHERE fk_publicacao_id = @PublicacaoId",
                new { PublicacaoId = publicacaoId },
                transaction: tx);

            foreach (var catId in categoriaIds.Distinct())
            {
                await conn.ExecuteAsync(
                    """
                    INSERT INTO pertence (fk_categoria_id, fk_publicacao_id)
                    VALUES (@CatId, @PublicacaoId)
                    """,
                    new { CatId = catId, PublicacaoId = publicacaoId },
                    transaction: tx);
            }
        });
    }

    public Task CriarVinculoEdicaoAsync(int publicacaoAntigaId, int publicacaoRecenteId, bool maisRecente)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                INSERT INTO vinculoedicao (publicacao_antiga_id, publicacao_recente_id, mais_recente)
                VALUES (@PublicacaoAntigaId, @PublicacaoRecenteId, @MaisRecente)
                """,
                new { PublicacaoAntigaId = publicacaoAntigaId, PublicacaoRecenteId = publicacaoRecenteId, MaisRecente = maisRecente },
                transaction: tx));
    }

    public Task<int> RegistrarNovaVersaoProcedureAsync(int publicacaoId, DateTime dataPublicacao, byte[]? arquivo, DateTime dataConferencia)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
        {
            await conn.ExecuteAsync(
                """
                CALL registrar_nova_versao(
                    @PublicacaoId,
                    CAST(@DataPublicacao AS DATE),
                    @Arquivo,
                    CAST(@DataConferencia AS DATE)
                );
                """,
                new
                {
                    PublicacaoId = publicacaoId,
                    DataPublicacao = dataPublicacao.Date,
                    Arquivo = arquivo,
                    DataConferencia = dataConferencia.Date
                },
                transaction: tx);

            return await conn.ExecuteScalarAsync<int>(
                "SELECT versao_vigente(@PublicacaoId);",
                new { PublicacaoId = publicacaoId },
                transaction: tx);
        });
    }

    public Task AtualizarArquivoVersaoAsync(int versaoId, byte[] arquivo, DateTime dataConferencia)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                UPDATE versaoarquivo
                SET arquivo = @Arquivo,
                    data_conferencia = CAST(@DataConferencia AS DATE)
                WHERE id = @VersaoId;
                """,
                new
                {
                    VersaoId = versaoId,
                    Arquivo = arquivo,
                    DataConferencia = dataConferencia.Date
                },
                transaction: tx));
    }

    public Task<int> IndexarPaginasLoteAsync(int versaoId, IReadOnlyList<PaginaExtraidaDto> paginas)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
        {
            if (paginas.Count == 0)
            {
                return 0;
            }

            var inseridas = 0;
            foreach (var pg in paginas)
            {
                await conn.ExecuteAsync(
                    """
                    INSERT INTO pagina (versao_id, numero_arquivo, numero_impresso, texto)
                    VALUES (@VersaoId, @NumeroArquivo, @NumeroImpresso, @Texto)
                    ON CONFLICT (versao_id, numero_arquivo)
                    DO UPDATE SET
                        numero_impresso = COALESCE(EXCLUDED.numero_impresso, pagina.numero_impresso),
                        texto = EXCLUDED.texto;
                    """,
                    new
                    {
                        VersaoId = versaoId,
                        pg.NumeroArquivo,
                        pg.NumeroImpresso,
                        pg.Texto
                    },
                    transaction: tx);
                inseridas++;
            }

            return inseridas;
        });
    }

    public Task TentarExcluirVersaoAsync(int versaoId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                "DELETE FROM versaoarquivo WHERE id = @VersaoId;",
                new { VersaoId = versaoId },
                transaction: tx));
    }

    public Task<int> AdicionarPaginaAsync(Pagina pagina)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO pagina (versao_id, numero_arquivo, numero_impresso, texto)
                VALUES (@VersaoId, @NumeroArquivo, @NumeroImpresso, @Texto)
                RETURNING id
                """,
                pagina,
                transaction: tx));
    }

    public Task<ArquivoDownloadDto?> ObterArquivoVersaoAsync(int versaoId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.QuerySingleOrDefaultAsync<ArquivoDownloadDto>(
                """
                SELECT
                    v.id AS versao_id,
                    p.titulo AS publicacao_titulo,
                    v.numero_versao,
                    v.arquivo
                FROM versaoarquivo v
                JOIN publicacao p ON p.id = v.publicacao_id
                WHERE v.id = @VersaoId
                """,
                new { VersaoId = versaoId },
                transaction: tx));
    }
}
