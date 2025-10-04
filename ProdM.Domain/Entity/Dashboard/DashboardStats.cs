namespace ProdM.Domain.Entity.Dashboard;

public class DashboardStats
{
    public int TotalDevices { get; set; }
    public int ActiveDevices { get; set; }
    public int InactiveDevices { get; set; }
    public int MessagesToday { get; set; }
    public DateTime? LastActivity { get; set; }
}
