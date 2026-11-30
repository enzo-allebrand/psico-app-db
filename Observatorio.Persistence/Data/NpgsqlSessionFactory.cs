using System.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Observatorio.Persistence.Data;

public class NpgsqlSessionFactory : IDbSessionFactory
{
    private readonly string _connectionString;

    public NpgsqlSessionFactory(IConfiguration configuration)
    {
        var raw = configuration.GetConnectionString("DbConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DbConnection não configurada.");

        var csb = new NpgsqlConnectionStringBuilder(raw);
        if (string.IsNullOrWhiteSpace(csb.ApplicationName))
        {
            csb.ApplicationName = "ObservatorioPortal.Web";
        }

        _connectionString = csb.ConnectionString;
    }

    public async Task<T> ExecuteAsync<T>(Func<IDbConnection, IDbTransaction, Task<T>> action, int? currentUserId = null)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        await ApplySessionContextAsync(conn, tx, currentUserId);

        var result = await action(conn, tx);
        await tx.CommitAsync();
        return result;
    }

    public async Task ExecuteAsync(Func<IDbConnection, IDbTransaction, Task> action, int? currentUserId = null)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        await ApplySessionContextAsync(conn, tx, currentUserId);

        await action(conn, tx);
        await tx.CommitAsync();
    }

    private static async Task ApplySessionContextAsync(NpgsqlConnection conn, NpgsqlTransaction tx, int? currentUserId)
    {
        // Aplica app.current_user_id no escopo da transacao para Row Level Security (06-lgpd-guardrail-observatorio.sql)
        var userIdValue = currentUserId.HasValue ? currentUserId.Value.ToString() : string.Empty;
        await conn.ExecuteAsync(
            "SELECT set_config('app.current_user_id', @UserId, true);",
            new { UserId = userIdValue },
            transaction: tx);
    }
}
