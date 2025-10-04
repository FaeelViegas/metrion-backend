using System.Data;
using ProdM.Database.Context;
using ProdM.Domain.Entity.Dashboard;

namespace ProdM.Database.Repository;

public sealed class DashboardRepository
{
    public async Task<DashboardStats> GetDashboardStats(int accountId)
    {
        try
        {
            var sql = $@"
                SELECT 
                    COUNT(*) as TotalDevices,
                    COUNT(CASE WHEN ""IsActive"" = 1 THEN 1 END) as ActiveDevices,
                    COUNT(CASE WHEN ""IsActive"" = 0 THEN 1 END) as InactiveDevices
                FROM ""Device"" 
                WHERE ""AccountId"" = {accountId}";

            var deviceStats = await PostgresContext.GetSql(sql);

            var messagesTodaySql = $@"
                SELECT COUNT(*) as MessagesToday
                FROM ""DeviceMessage"" dm
                INNER JOIN ""Device"" d ON dm.""DeviceId"" = d.""DeviceId""
                WHERE d.""AccountId"" = {accountId} 
                AND DATE(dm.""DateMessage"") = CURRENT_DATE";

            var messagesStats = await PostgresContext.GetSql(messagesTodaySql);

            var lastActivitySql = $@"
                SELECT MAX(dm.""DateMessage"") as LastActivity
                FROM ""DeviceMessage"" dm
                INNER JOIN ""Device"" d ON dm.""DeviceId"" = d.""DeviceId""
                WHERE d.""AccountId"" = {accountId}";

            var lastActivityStats = await PostgresContext.GetSql(lastActivitySql);

            return new DashboardStats
            {
                TotalDevices = deviceStats.Rows.Count > 0 ? Convert.ToInt32(deviceStats.Rows[0]["TotalDevices"]) : 0,
                ActiveDevices = deviceStats.Rows.Count > 0 ? Convert.ToInt32(deviceStats.Rows[0]["ActiveDevices"]) : 0,
                InactiveDevices = deviceStats.Rows.Count > 0 ? Convert.ToInt32(deviceStats.Rows[0]["InactiveDevices"]) : 0,
                MessagesToday = messagesStats.Rows.Count > 0 ? Convert.ToInt32(messagesStats.Rows[0]["MessagesToday"]) : 0,
                LastActivity = lastActivityStats.Rows.Count > 0 && lastActivityStats.Rows[0]["LastActivity"] != DBNull.Value 
                    ? Convert.ToDateTime(lastActivityStats.Rows[0]["LastActivity"]) 
                    : null
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar estatísticas do dashboard: {ex.Message}");
            throw;
        }
    }

    public async Task<List<MessagesByDay>> GetMessagesByDay(int accountId)
    {
        try
        {
            var sql = $@"
                SELECT 
                    DATE(dm.""DateMessage"") as MessageDate,
                    COUNT(*) as MessageCount
                FROM ""DeviceMessage"" dm
                INNER JOIN ""Device"" d ON dm.""DeviceId"" = d.""DeviceId""
                WHERE d.""AccountId"" = {accountId} 
                AND dm.""DateMessage"" >= CURRENT_DATE - INTERVAL '7 days'
                GROUP BY DATE(dm.""DateMessage"")
                ORDER BY MessageDate";

            var result = await PostgresContext.GetSql(sql);
            var messagesByDay = new List<MessagesByDay>();

            // Preencher os últimos 7 dias, mesmo se não houver dados
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Today.AddDays(-i);
                var count = 0;

                if (result != null)
                {
                    var row = result.AsEnumerable()
                        .FirstOrDefault(r => Convert.ToDateTime(r["MessageDate"]).Date == date.Date);
                    
                    if (row != null)
                    {
                        count = Convert.ToInt32(row["MessageCount"]);
                    }
                }

                messagesByDay.Add(new MessagesByDay
                {
                    Date = date.ToString("yyyy-MM-dd"),
                    Count = count
                });
            }

            return messagesByDay;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar mensagens por dia: {ex.Message}");
            throw;
        }
    }

    public async Task<DeviceStatusChart> GetDeviceStatusChart(int accountId)
    {
        try
        {
            var sql = $@"
                SELECT 
                    COUNT(CASE WHEN ""IsActive"" = 1 THEN 1 END) as Active,
                    COUNT(CASE WHEN ""IsActive"" = 0 THEN 1 END) as Inactive
                FROM ""Device"" 
                WHERE ""AccountId"" = {accountId}";

            var result = await PostgresContext.GetSql(sql);

            return new DeviceStatusChart
            {
                Active = result.Rows.Count > 0 ? Convert.ToInt32(result.Rows[0]["Active"]) : 0,
                Inactive = result.Rows.Count > 0 ? Convert.ToInt32(result.Rows[0]["Inactive"]) : 0
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar status dos dispositivos: {ex.Message}");
            throw;
        }
    }

    public async Task<List<RecentActivity>> GetRecentActivity(int accountId)
    {
        try
        {
            var sql = $@"
                SELECT 
                    d.""Name"" as DeviceName,
                    d.""Ident"" as DeviceIdent,
                    dm.""DateMessage"" as Timestamp,
                    'message' as Type
                FROM ""DeviceMessage"" dm
                INNER JOIN ""Device"" d ON dm.""DeviceId"" = d.""DeviceId""
                WHERE d.""AccountId"" = {accountId}
                ORDER BY dm.""DateMessage"" DESC
                LIMIT 5";

            var result = await PostgresContext.GetSql(sql);
            var activities = new List<RecentActivity>();

            if (result != null)
            {
                foreach (DataRow row in result.Rows)
                {
                    activities.Add(new RecentActivity
                    {
                        DeviceName = row["DeviceName"].ToString() ?? "",
                        DeviceIdent = row["DeviceIdent"].ToString() ?? "",
                        Timestamp = Convert.ToDateTime(row["Timestamp"]),
                        Type = row["Type"].ToString() ?? "message"
                    });
                }
            }

            return activities;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar atividade recente: {ex.Message}");
            throw;
        }
    }
}