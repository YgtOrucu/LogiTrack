using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.ViewComponents.AdminLayoutViewComponent
{
    public class AdminLayoutNavbar : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View("~/Views/Shared/Components/AdminLayoutViewComponent/AdminLayoutNavbar.cshtml");
        }
    }
}
