using LogiTrack.Dtos;
using LogiTrack.Services;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.Controllers
{
    public class ShipmentsController : Controller
    {
        private readonly IShipmentService _shipmentService; 
        private readonly CsvImportService _csvService;

        public ShipmentsController(IShipmentService shipmentService, CsvImportService csvService)
        {
            _shipmentService = shipmentService;
            _csvService = csvService;
        }
        public async Task<IActionResult> Index(ShipmentFilterDto filter)
        {
            filter.PageSize = 12;
            if (filter.PageNumber < 1) filter.PageNumber = 1;

            var model = await _shipmentService.GetPagedShipmentsAsync(filter);

            ViewBag.Filters = filter;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(524_288_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 524_288_000)]
        public async Task<IActionResult> BulkImport(IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                TempData["ImportError"] = "Lütfen geçerli bir CSV dosyası seçin.";
                return RedirectToAction("Index", "Dashboard");
            }

            if (!csvFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                TempData["ImportError"] = "Sadece .csv formatı desteklenmektedir.";
                return RedirectToAction("Index", "Dashboard");
            }

            try
            {
                using var stream = csvFile.OpenReadStream();

                var (eklenen, hatali) = await _csvService.ImportAsync(stream);

                TempData["ImportSuccess"] = hatali == 0
                    ? $"{eklenen:N0} kayıt başarıyla içe aktarıldı."
                    : $"{eklenen:N0} kayıt aktarıldı, {hatali:N0} satır hatalı olduğu için atlandı.";
            }
            catch (Exception ex)
            {
                TempData["ImportError"] = $"İçe aktarma hatası: {ex.Message}";
            }

            return RedirectToAction("Index", "Dashboard");
        }

    }
}
