using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.ViewComponents.AdminLayoutViewComponent
{
    public class AdminLayoutHead : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View("~/Views/Shared/Components/AdminLayoutViewComponent/AdminLayoutHead.cshtml");
        }
    }
}
