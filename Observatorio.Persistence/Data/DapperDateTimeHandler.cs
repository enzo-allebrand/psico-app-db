using System.Data;
using Dapper;

namespace Observatorio.Persistence.Data;

public class DapperDateTimeHandler : SqlMapper.TypeHandler<DateTime>
{
    public override void SetValue(IDbDataParameter parameter, DateTime value)
    {
        parameter.DbType = DbType.Date;
        parameter.Value = DateOnly.FromDateTime(value);
    }

    public override DateTime Parse(object value)
    {
        return value switch
        {
            DateOnly dateOnly => dateOnly.ToDateTime(TimeOnly.MinValue),
            DateTime dateTime => dateTime,
            DateTimeOffset dateTimeOffset => dateTimeOffset.DateTime,
            _ => Convert.ToDateTime(value)
        };
    }
}
