using Dapper;
using Observatorio.Common;
using Observatorio.Domain.Interfaces.Application;
using Observatorio.Domain.Interfaces.Repositories;
using Observatorio.Domain.DTO;
using Observatorio.Domain.Entities;
using Observatorio.Persistence.Data;

namespace Observatorio.Persistence.Repositories;

public class GestaoAuditoriaRepository : IGestaoAuditoriaRepository
{
    private readonly IDbSessionFactory _db;

    public GestaoAuditoriaRepository(IDbSessionFactory db)
    {
        _db = db;
    }

    public Task<IReadOnlyList<MetricaGestoraDto>> ListarMetricasGestoraViewAsync()
    {
        return _db.ExecuteAsync<IReadOnlyList<MetricaGestoraDto>>(async (conn, tx) =>
            (await conn.QueryAsync<MetricaGestoraDto>(
                """
                SELECT
                    municipio,
                    perfil,
                    termo_agregado,
                    total_consultas,
                    usuarios_distintos
                FROM vw_metricas_uso_gestora
                """,
                transaction: tx)).ToList());
    }

    public Task<int> ContarConsultasExpiradasAsync()
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                SELECT COUNT(*)
                FROM consulta
                WHERE data_hora + make_interval(days => prazo_guarda_dias) < now();
                """,
                transaction: tx));
    }

    public Task<int> ContarConsultasAtivasAsync()
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteScalarAsync<int>(
                """
                SELECT COUNT(*)
                FROM consulta
                WHERE data_hora + make_interval(days => prazo_guarda_dias) >= now();
                """,
                transaction: tx));
    }

    public Task ExecutarExpurgoConsultasVencidasProcedureAsync()
    {
        return _db.ExecuteAsync(async (conn, tx) =>
            await conn.ExecuteAsync("CALL expurgar_consultas_vencidas();", transaction: tx));
    }

    public Task<IReadOnlyList<LogAuditoria>> ListarLogsAuditoriaAsync(string? filtroTabela = null, int limite = 100)
    {
        return _db.ExecuteAsync<IReadOnlyList<LogAuditoria>>(async (conn, tx) =>
            (await conn.QueryAsync<LogAuditoria>(
                """
                SELECT
                    id_log,
                    tabela,
                    id_registro,
                    operacao,
                    dados_antigos,
                    dados_novos,
                    quando,
                    usuario,
                    aplicacao
                FROM log_auditoria
                WHERE (@FiltroTabela IS NULL OR @FiltroTabela = '' OR tabela = @FiltroTabela)
                ORDER BY id_log DESC
                LIMIT @Limite
                """,
                new { FiltroTabela = filtroTabela?.Trim(), Limite = SqlSeguro.Limitar(limite, 1, 500) },
                transaction: tx)).ToList());
    }

    public async Task<bool> TestarConexaoAsync()
    {
        try
        {
            var ok = await _db.ExecuteAsync(async (conn, tx) =>
                await conn.ExecuteScalarAsync<int>("SELECT 1;", transaction: tx));
            return ok == 1;
        }
        catch
        {
            return false;
        }
    }
}
