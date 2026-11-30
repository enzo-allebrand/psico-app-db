using Dapper;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;
using Observatorio.Persistence.Data;

namespace Observatorio.Persistence.Repositories;

public class LeiRepository : ILeiRepository
{
    private readonly IDbSessionFactory _db;

    public LeiRepository(IDbSessionFactory db)
    {
        _db = db;
    }

    public Task<IReadOnlyList<LeiResumoDto>> ListarLeisAsync()
    {
        return _db.ExecuteAsync<IReadOnlyList<LeiResumoDto>>(async (conn, tx) =>
            (await conn.QueryAsync<LeiResumoDto>(
                """
                SELECT
                    l.id,
                    l.numero,
                    l.data_lei,
                    l.ementa,
                    l.situacao_vigencia,
                    l.data_conferencia,
                    f.nome AS fonte_nome,
                    l.publicacao_id,
                    total_citacoes_lei(l.id) AS total_citacoes_funcao,
                    COUNT(DISTINCT v.publicacao_id) AS publicacoes_que_citam
                FROM lei l
                JOIN fonte f ON f.id = l.fonte_id
                LEFT JOIN citacaolei cl   ON cl.lei_id = l.id
                LEFT JOIN pagina pg       ON pg.id = cl.pagina_id
                LEFT JOIN versaoarquivo v ON v.id = pg.versao_id AND v.vigente = true
                GROUP BY l.id, l.numero, l.data_lei, l.ementa, l.situacao_vigencia,
                         l.data_conferencia, f.nome, l.publicacao_id
                ORDER BY total_citacoes_funcao DESC, l.numero
                """,
                transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<CitacaoLeiDetalheDto>> ListarCitacoesAsync(int? leiId = null)
    {
        return _db.ExecuteAsync<IReadOnlyList<CitacaoLeiDetalheDto>>(async (conn, tx) =>
            (await conn.QueryAsync<CitacaoLeiDetalheDto>(
                """
                SELECT
                    cl.id AS citacao_id,
                    l.id AS lei_id,
                    l.numero AS lei_numero,
                    p.id AS publicacao_id,
                    p.titulo AS publicacao_titulo,
                    v.numero_versao,
                    v.vigente AS versao_vigente,
                    pg.id AS pagina_id,
                    pg.numero_arquivo,
                    pg.numero_impresso
                FROM citacaolei cl
                JOIN lei l           ON l.id = cl.lei_id
                JOIN pagina pg       ON pg.id = cl.pagina_id
                JOIN versaoarquivo v ON v.id = pg.versao_id
                JOIN publicacao p    ON p.id = v.publicacao_id
                WHERE (@LeiId IS NULL OR l.id = @LeiId)
                ORDER BY l.numero, p.titulo, pg.numero_arquivo
                """,
                new { LeiId = leiId },
                transaction: tx)).ToList());
    }

    public Task<int> CriarLeiAsync(Lei lei)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO lei (numero, data_lei, ementa, situacao_vigencia, data_conferencia, fonte_id, publicacao_id)
                VALUES (@Numero, @DataLei, @Ementa, @SituacaoVigencia, @DataConferencia, @FonteId, @PublicacaoId)
                RETURNING id
                """,
                lei,
                transaction: tx));
    }

    public Task AtualizarVigenciaLeiAsync(int leiId, string situacaoVigencia, DateTime dataConferencia, int? publicacaoId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                UPDATE lei
                SET situacao_vigencia = @SituacaoVigencia,
                    data_conferencia = @DataConferencia,
                    publicacao_id = @PublicacaoId
                WHERE id = @LeiId;
                """,
                new
                {
                    LeiId = leiId,
                    SituacaoVigencia = situacaoVigencia,
                    DataConferencia = dataConferencia.Date,
                    PublicacaoId = publicacaoId
                },
                transaction: tx));
    }

    public Task VincularCitacaoAsync(int paginaId, int leiId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                INSERT INTO citacaolei (pagina_id, lei_id)
                VALUES (@PaginaId, @LeiId)
                ON CONFLICT (pagina_id, lei_id) DO NOTHING;
                """,
                new { PaginaId = paginaId, LeiId = leiId },
                transaction: tx));
    }
}
