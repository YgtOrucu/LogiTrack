using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.ViewComponents.AdminLayoutViewComponent
{
    public class AdminLayoutSidebar : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View("~/Views/Shared/Components/AdminLayoutViewComponent/AdminLayoutSidebar.cshtml");
        }
    }
}
