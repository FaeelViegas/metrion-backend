namespace ProdM.Domain.Entity.Dashboard;

public class RecentActivity
{
    public string DeviceName { get; set; } = "";
    public string DeviceIdent { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public string Type { get; set; } = "";
}