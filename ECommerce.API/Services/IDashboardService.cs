using ECommerce.API.DTOs.Dashboard;

namespace ECommerce.API.Services;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboardSummaryAsync();
}