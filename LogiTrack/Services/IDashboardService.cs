using LogiTrack.Dtos;

namespace LogiTrack.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardViewAsync();
    }
}
