using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.ViewComponents.AdminLayoutViewComponent
{
    public class AdminLayoutScript : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View("~/Views/Shared/Components/AdminLayoutViewComponent/AdminLayoutScript.cshtml");
        }
    }
}
