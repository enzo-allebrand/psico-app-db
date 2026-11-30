using System.Diagnostics;
using Dapper;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Persistence.Data;

namespace Observatorio.Persistence.Repositories;

public class BuscaRepository : IBuscaRepository
{
    private readonly IDbSessionFactory _db;

    public BuscaRepository(IDbSessionFactory db)
    {
        _db = db;
    }

    public Task<(IReadOnlyList<ResultadoBuscaDto> Resultados, long TempoMs)> BuscarPaginasFtsAsync(int usuarioId, string termo, string finalidade, int prazoGuardaDias, bool incluirNaoVigentes)
    {
        return _db.ExecuteAsync<(IReadOnlyList<ResultadoBuscaDto>, long)>(async (conn, tx) =>
        {
            await conn.ExecuteAsync(
                """
                INSERT INTO consulta (usuario_id, termo, finalidade, prazo_guarda_dias)
                VALUES (@UsuarioId, @Termo, @Finalidade, @PrazoGuardaDias);
                """,
                new
                {
                    UsuarioId = usuarioId,
                    Termo = termo.Trim(),
                    Finalidade = finalidade.Trim(),
                    PrazoGuardaDias = prazoGuardaDias
                },
                transaction: tx);

            var sw = Stopwatch.StartNew();

            var lista = (await conn.QueryAsync<ResultadoBuscaDto>(
                """
                SELECT
                    pg.id AS pagina_id,
                    p.id AS publicacao_id,
                    p.titulo,
                    p.tipo,
                    p.endereco AS endereco_oficial,
                    v.id AS versao_id,
                    v.numero_versao,
                    v.vigente,
                    v.data_conferencia,
                    pg.numero_arquivo,
                    pg.numero_impresso,
                    ts_headline(
                        'portuguese',
                        pg.texto,
                        plainto_tsquery('portuguese', @Termo),
                        'StartSel=<mark>, StopSel=</mark>, MaxWords=40, MinWords=12'
                    ) AS trecho_destacado,
                    pg.texto AS texto_completo,
                    ts_rank(
                        to_tsvector('portuguese', pg.texto),
                        plainto_tsquery('portuguese', @Termo)
                    ) AS relevancia,
                    (COALESCE(octet_length(v.arquivo), 0) > 100) AS tem_pdf_real
                FROM pagina pg
                JOIN versaoarquivo v ON v.id = pg.versao_id
                JOIN publicacao p    ON p.id = v.publicacao_id
                WHERE (@IncluirNaoVigentes = true OR v.vigente = true)
                  AND to_tsvector('portuguese', pg.texto) @@ plainto_tsquery('portuguese', @Termo)
                ORDER BY v.vigente DESC, relevancia DESC, p.id, pg.numero_arquivo
                LIMIT 100
                """,
                new
                {
                    Termo = termo.Trim(),
                    IncluirNaoVigentes = incluirNaoVigentes
                },
                transaction: tx)).ToList();

            sw.Stop();
            return (lista, sw.ElapsedMilliseconds);
        }, currentUserId: usuarioId);
    }
}
