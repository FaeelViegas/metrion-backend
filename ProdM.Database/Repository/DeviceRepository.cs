using System.Data;
using ProdM.Database.Context;
using ProdM.Database.Repository.Base;
using ProdM.Domain.Entity.Device;

namespace ProdM.Database.Repository;

public sealed class DeviceRepository : BaseRepository<Device>
{

    public async Task<Device> GetByIdent(string ident)
    {
        string sql = $@"SELECT * FROM ""Device"" WHERE ""Ident"" = '{ident.Replace("'", "''")}' AND ""IsActive"" = 1";
        DataTable dt = await PostgresContext.GetSql(sql);

        Device model = PopularRecord(new Device(), dt);
        return model;
    }

    public async Task<List<Device>> GetDeviceById(int accountId, int id)
    {
        ProtocolRepository protocolRepository = new();
        string sql = $@"SELECT *FROM ""Device"" WHERE ""DeviceId"" = {id}";
        DataTable dt = await PostgresContext.GetSql(sql);

        List<Device> list = PopularList(new Device(), dt);
        for (int i = 0; i < list.Count; i++)
        {
            list[i].Protocol = await protocolRepository.GetById(accountId, list[i].ProtocolId);
        }

        return list;
    }

    public async Task<List<Device>> GetDeviceById(int id)
    {
        ProtocolRepository protocolRepository = new();
        string sql = $@"SELECT * FROM ""Device"" WHERE ""DeviceId"" = {id}";
        DataTable dt = await PostgresContext.GetSql(sql);

        List<Device> list = PopularList(new Device(), dt);
        for (int i = 0; i < list.Count; i++)
        {
            list[i].Protocol = await protocolRepository.GetById(0, list[i].ProtocolId);
        }

        return list;
    }
}