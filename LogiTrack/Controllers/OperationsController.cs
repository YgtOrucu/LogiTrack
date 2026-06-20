using LogiTrack.Dtos;
using LogiTrack.Services;
using Microsoft.AspNetCore.Mvc;

namespace LogiTrack.Controllers
{
    public class OperationsController : Controller
    {

        private readonly IOperationService _operationService;

        public OperationsController(IOperationService operationService)
        {
            _operationService = operationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var shipments = await _operationService.GetTop7ShipmentsAsync();
            return View(shipments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShipmentCrudDto dto)
        {
            if (!ModelState.IsValid)
            {
                var shipments = await _operationService.GetTop7ShipmentsAsync();
                return View(nameof(Index), shipments);
            }

            await _operationService.CreateShipmentAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ShipmentCrudDto dto)
        {
            if (dto.Id <= 0) return BadRequest();

            if (!ModelState.IsValid)
            {
                var shipments = await _operationService.GetTop7ShipmentsAsync();
                return View(nameof(Index), shipments);
            }

            await _operationService.UpdateShipmentAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return Json(new { success = false, message = "Geçersiz ID" });

            bool isDeleted = await _operationService.DeleteShipmentAsync(id);

            if (isDeleted)
                return Json(new { success = true, message = "Kayıt başarıyla silindi." });

            return Json(new { success = false, message = "Kayıt silinirken bir hata oluştu." });
        }
    }
}
