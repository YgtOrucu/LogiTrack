using LogiTrack.Services;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }
        public async Task<IActionResult> Index()
        {
            var getdata = await _dashboardService.GetDashboardViewAsync();
            return View(getdata);
        }
    }
}
