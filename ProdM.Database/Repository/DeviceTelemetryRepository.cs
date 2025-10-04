using ProdM.Database.Context;
using ProdM.Database.Repository.Base;
using ProdM.Domain.Entity.Device;

namespace ProdM.Database.Repository;

public sealed class DeviceTelemetryRepository : BaseRepository<DeviceTelemetry>
{
    public async Task UpdateMessageStatus(int messageId, int status)
    {
        string sql = $@"UPDATE ""DeviceMessage"" SET ""Status"" = {status} WHERE ""MessageId"" = {messageId}";
        await PostgresContext.ExecuteSql(sql);
    }
}