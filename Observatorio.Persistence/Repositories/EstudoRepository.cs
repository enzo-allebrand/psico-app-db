using Dapper;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;
using Observatorio.Persistence.Data;

namespace Observatorio.Persistence.Repositories;

public class EstudoRepository : IEstudoRepository
{
    private readonly IDbSessionFactory _db;

    public EstudoRepository(IDbSessionFactory db)
    {
        _db = db;
    }

    public Task<IReadOnlyList<ListaLeitura>> ListarMinhasListasAsync(int usuarioId)
    {
        return _db.ExecuteAsync<IReadOnlyList<ListaLeitura>>(async (conn, tx) =>
            (await conn.QueryAsync<ListaLeitura>(
                """
                SELECT id, usuario_id, nome_lista
                FROM listaleitura
                WHERE usuario_id = @UsuarioId
                ORDER BY nome_lista
                """,
                new { UsuarioId = usuarioId },
                transaction: tx)).ToList(),
            currentUserId: usuarioId);
    }

    public Task<IReadOnlyList<ItemListaDetalheDto>> ListarItensDasMinhasListasAsync(int usuarioId)
    {
        return _db.ExecuteAsync<IReadOnlyList<ItemListaDetalheDto>>(async (conn, tx) =>
            (await conn.QueryAsync<ItemListaDetalheDto>(
                """
                SELECT
                    il.id,
                    il.lista_id,
                    ll.nome_lista,
                    il.publicacao_id,
                    p.titulo AS publicacao_titulo,
                    il.pagina_id,
                    pg.numero_arquivo,
                    pg.numero_impresso,
                    v.numero_versao,
                    v.vigente AS versao_vigente
                FROM itemlista il
                JOIN listaleitura ll ON ll.id = il.lista_id
                JOIN publicacao p    ON p.id = il.publicacao_id
                LEFT JOIN pagina pg  ON pg.id = il.pagina_id
                LEFT JOIN versaoarquivo v ON v.id = pg.versao_id
                WHERE ll.usuario_id = @UsuarioId
                ORDER BY ll.nome_lista, p.titulo, pg.numero_arquivo
                """,
                new { UsuarioId = usuarioId },
                transaction: tx)).ToList(),
            currentUserId: usuarioId);
    }

    public Task<int> CriarListaLeituraAsync(int usuarioId, string nomeLista)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO listaleitura (usuario_id, nome_lista)
                VALUES (@UsuarioId, @NomeLista)
                RETURNING id
                """,
                new { UsuarioId = usuarioId, NomeLista = nomeLista.Trim() },
                transaction: tx),
            currentUserId: usuarioId);
    }

    public Task ExcluirListaLeituraAsync(int usuarioId, int listaId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                "DELETE FROM listaleitura WHERE id = @ListaId AND usuario_id = @UsuarioId;",
                new { ListaId = listaId, UsuarioId = usuarioId },
                transaction: tx),
            currentUserId: usuarioId);
    }

    public Task AdicionarItemListaAsync(int usuarioId, int listaId, int publicacaoId, int? paginaId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                INSERT INTO itemlista (lista_id, publicacao_id, pagina_id)
                SELECT ll.id, @PublicacaoId, @PaginaId
                FROM listaleitura ll
                WHERE ll.id = @ListaId
                  AND ll.usuario_id = @UsuarioId
                ON CONFLICT (lista_id, publicacao_id, pagina_id) DO NOTHING;
                """,
                new { ListaId = listaId, UsuarioId = usuarioId, PublicacaoId = publicacaoId, PaginaId = paginaId },
                transaction: tx),
            currentUserId: usuarioId);
    }

    public Task RemoverItemListaAsync(int usuarioId, int itemId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                DELETE FROM itemlista il
                USING listaleitura ll
                WHERE il.lista_id = ll.id
                  AND il.id = @ItemId
                  AND ll.usuario_id = @UsuarioId;
                """,
                new { ItemId = itemId, UsuarioId = usuarioId },
                transaction: tx),
            currentUserId: usuarioId);
    }

    public Task<IReadOnlyList<AnotacaoDetalheDto>> ListarMinhasAnotacoesAsync(int usuarioId)
    {
        return _db.ExecuteAsync<IReadOnlyList<AnotacaoDetalheDto>>(async (conn, tx) =>
            (await conn.QueryAsync<AnotacaoDetalheDto>(
                """
                SELECT
                    a.id,
                    a.usuario_id,
                    a.pagina_id,
                    p.id AS publicacao_id,
                    p.titulo AS publicacao_titulo,
                    v.numero_versao,
                    v.vigente AS versao_vigente,
                    pg.numero_arquivo,
                    pg.numero_impresso,
                    a.trecho,
                    a.data_criacao
                FROM anotacao a
                JOIN pagina pg       ON pg.id = a.pagina_id
                JOIN versaoarquivo v ON v.id = pg.versao_id
                JOIN publicacao p    ON p.id = v.publicacao_id
                WHERE a.usuario_id = @UsuarioId
                ORDER BY a.data_criacao DESC, a.id DESC
                """,
                new { UsuarioId = usuarioId },
                transaction: tx)).ToList(),
            currentUserId: usuarioId);
    }

    public Task<int> CriarAnotacaoAsync(int usuarioId, int paginaId, string trecho)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO anotacao (usuario_id, pagina_id, trecho, data_criacao)
                VALUES (@UsuarioId, @PaginaId, @Trecho, CURRENT_DATE)
                RETURNING id
                """,
                new { UsuarioId = usuarioId, PaginaId = paginaId, Trecho = trecho.Trim() },
                transaction: tx),
            currentUserId: usuarioId);
    }

    public Task ExcluirAnotacaoAsync(int usuarioId, int anotacaoId)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                "DELETE FROM anotacao WHERE id = @AnotacaoId AND usuario_id = @UsuarioId;",
                new { AnotacaoId = anotacaoId, UsuarioId = usuarioId },
                transaction: tx),
            currentUserId: usuarioId);
    }

    public Task<IReadOnlyList<MinhaConsultaDto>> ListarMinhasConsultasAsync(int usuarioId)
    {
        return _db.ExecuteAsync<IReadOnlyList<MinhaConsultaDto>>(async (conn, tx) =>
            (await conn.QueryAsync<MinhaConsultaDto>(
                """
                SELECT
                    c.id,
                    c.termo,
                    c.finalidade,
                    c.prazo_guarda_dias,
                    c.data_hora,
                    (c.data_hora + make_interval(days => c.prazo_guarda_dias) < now()) AS prazo_expirado
                FROM consulta c
                WHERE c.usuario_id = @UsuarioId
                ORDER BY c.data_hora DESC
                LIMIT 50
                """,
                new { UsuarioId = usuarioId },
                transaction: tx)).ToList(),
            currentUserId: usuarioId);
    }
}
