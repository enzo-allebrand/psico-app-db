using Dapper;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.Entities;
using Observatorio.Persistence.Data;

namespace Observatorio.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly IDbSessionFactory _db;

    public UsuarioRepository(IDbSessionFactory db)
    {
        _db = db;
    }

    public Task<Usuario?> ObterPorEmailAsync(string email)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.QuerySingleOrDefaultAsync<Usuario>(
                """
                SELECT id, nome, email, senha, perfil, municipio
                FROM usuario
                WHERE LOWER(email) = LOWER(@Email)
                """,
                new { Email = email },
                transaction: tx));
    }

    public Task<Usuario?> ObterPorIdAsync(int id)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.QuerySingleOrDefaultAsync<Usuario>(
                """
                SELECT id, nome, email, senha, perfil, municipio
                FROM usuario
                WHERE id = @Id
                """,
                new { Id = id },
                transaction: tx));
    }

    public Task<IReadOnlyList<Usuario>> ListarTodosAsync()
    {
        return _db.ExecuteAsync<IReadOnlyList<Usuario>>(async (conn, tx) =>
            (await conn.QueryAsync<Usuario>(
                """
                SELECT id, nome, email, senha, perfil, municipio
                FROM usuario
                ORDER BY
                    CASE perfil
                        WHEN 'admin' THEN 0
                        WHEN 'profissional' THEN 1
                        WHEN 'curador' THEN 2
                        WHEN 'gestor' THEN 3
                        WHEN 'estudante' THEN 4
                        ELSE 5
                    END,
                    nome
                """,
                transaction: tx)).ToList());
    }

    public Task<int> CriarAsync(Usuario usuario)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO usuario (nome, email, senha, perfil, municipio)
                VALUES (@Nome, @Email, @Senha, @Perfil, @Municipio)
                RETURNING id
                """,
                usuario,
                transaction: tx));
    }

    public Task<int> AtualizarPerfilAsync(int id, string perfil)
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync(
                """
                UPDATE usuario
                SET perfil = @Perfil
                WHERE id = @Id
                """,
                new { Id = id, Perfil = perfil },
                transaction: tx));
    }
}
