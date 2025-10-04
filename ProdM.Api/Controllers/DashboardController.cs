using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProdM.Database.Repository;
using ProdM.Domain.Entity.Dashboard;

namespace ProdM.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/Dashboard")]
public class DashboardController : ControllerBase
{
    private readonly DashboardRepository _dashboardRepository;

    public DashboardController(DashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStats>> GetDashboardStats()
    {
        try
        {
            var accountId = GetAccountId();
            var stats = await _dashboardRepository.GetDashboardStats(accountId);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar estatísticas: {ex.Message}");
        }
    }

    [HttpGet("messages-by-day")]
    public async Task<ActionResult<List<MessagesByDay>>> GetMessagesByDay()
    {
        try
        {
            var accountId = GetAccountId();
            var messagesByDay = await _dashboardRepository.GetMessagesByDay(accountId);
            return Ok(messagesByDay);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar mensagens por dia: {ex.Message}");
        }
    }

    [HttpGet("device-status")]
    public async Task<ActionResult<DeviceStatusChart>> GetDeviceStatusChart()
    {
        try
        {
            var accountId = GetAccountId();
            var statusChart = await _dashboardRepository.GetDeviceStatusChart(accountId);
            return Ok(statusChart);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar status dos dispositivos: {ex.Message}");
        }
    }

    [HttpGet("recent-activity")]
    public async Task<ActionResult<List<RecentActivity>>> GetRecentActivity()
    {
        try
        {
            var accountId = GetAccountId();
            var activity = await _dashboardRepository.GetRecentActivity(accountId);
            return Ok(activity);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar atividade recente: {ex.Message}");
        }
    }

    private int GetAccountId()
    {
        var accountIdClaim = User.FindFirst("AccountId")?.Value;
        if (int.TryParse(accountIdClaim, out int accountId))
        {
            return accountId;
        }

        return 1; // Fallback para desenvolvimento
    }
}