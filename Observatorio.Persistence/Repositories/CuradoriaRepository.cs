using Dapper;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Persistence.Data;

namespace Observatorio.Persistence.Repositories;

public class CuradoriaRepository : ICuradoriaRepository
{
    private readonly IDbSessionFactory _db;

    public CuradoriaRepository(IDbSessionFactory db)
    {
        _db = db;
    }

    public Task<IReadOnlyList<ClassificacaoDetalheDto>> ListarClassificacoesAsync(string? filtroOrigem = null)
    {
        return _db.ExecuteAsync<IReadOnlyList<ClassificacaoDetalheDto>>(async (conn, tx) =>
            (await conn.QueryAsync<ClassificacaoDetalheDto>(
                """
                SELECT
                    c.id,
                    c.publicacao_id,
                    p.titulo AS publicacao_titulo,
                    c.eixo_id,
                    e.nome AS eixo_nome,
                    c.origem,
                    c.curador_id,
                    u.nome AS curador_nome,
                    c.data_classificacao,
                    (r.fk_classificacao_id IS NOT NULL) AS revisada_em_tabela_revisa,
                    r.data_revisao
                FROM classificacao c
                JOIN publicacao p ON p.id = c.publicacao_id
                JOIN eixo e       ON e.id = c.eixo_id
                LEFT JOIN usuario u ON u.id = c.curador_id
                LEFT JOIN LATERAL (
                    SELECT fk_classificacao_id, data_revisao
                    FROM revisa
                    WHERE fk_classificacao_id = c.id
                    ORDER BY data_revisao DESC
                    LIMIT 1
                ) r ON true
                WHERE (@FiltroOrigem IS NULL OR @FiltroOrigem = '' OR c.origem = @FiltroOrigem)
                ORDER BY
                    CASE WHEN c.origem = 'IA' THEN 0 ELSE 1 END,
                    p.titulo,
                    e.nome
                """,
                new { FiltroOrigem = filtroOrigem },
                transaction: tx)).ToList());
    }

    public Task<IReadOnlyList<EixoResumoDto>> ListarEixosResumoAsync()
    {
        return _db.ExecuteAsync<IReadOnlyList<EixoResumoDto>>(async (conn, tx) =>
            (await conn.QueryAsync<EixoResumoDto>(
                """
                SELECT
                    e.id,
                    e.nome,
                    COUNT(DISTINCT c.id) AS total_classificacoes,
                    COUNT(DISTINCT r.fk_classificacao_id) AS revisadas_por_curador
                FROM eixo e
                LEFT JOIN classificacao c ON c.eixo_id = e.id
                LEFT JOIN revisa r        ON r.fk_classificacao_id = c.id
                GROUP BY e.id, e.nome
                ORDER BY total_classificacoes DESC, e.nome
                """,
                transaction: tx)).ToList());
    }

    public Task<int> CriarEixoAsync(string nome)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                "INSERT INTO eixo (nome) VALUES (@Nome) RETURNING id;",
                new { Nome = nome.Trim() },
                transaction: tx));
    }

    public Task CriarClassificacaoAsync(int publicacaoId, int eixoId, string origem, int? curadorId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                INSERT INTO classificacao (publicacao_id, eixo_id, origem, curador_id, data_classificacao)
                VALUES (@PublicacaoId, @EixoId, @Origem, @CuradorId, CURRENT_DATE);
                """,
                new
                {
                    PublicacaoId = publicacaoId,
                    EixoId = eixoId,
                    Origem = origem,
                    CuradorId = curadorId
                },
                transaction: tx));
    }

    public Task HomologarClassificacaoAsync(int classificacaoId, int curadorId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                UPDATE classificacao
                SET origem = 'Curador',
                    curador_id = @CuradorId,
                    data_classificacao = CURRENT_DATE
                WHERE id = @ClassificacaoId;
                """,
                new { ClassificacaoId = classificacaoId, CuradorId = curadorId },
                transaction: tx));
    }

    public Task ExcluirClassificacaoAsync(int classificacaoId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                "DELETE FROM classificacao WHERE id = @ClassificacaoId;",
                new { ClassificacaoId = classificacaoId },
                transaction: tx));
    }
}
