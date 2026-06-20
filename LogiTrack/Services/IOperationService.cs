using LogiTrack.Dtos;

namespace LogiTrack.Services
{
    public interface IOperationService
    {
        Task<List<ShipmentCrudDto>> GetTop7ShipmentsAsync();
        Task<bool> CreateShipmentAsync(ShipmentCrudDto dto);
        Task<bool> UpdateShipmentAsync(ShipmentCrudDto dto);
        Task<bool> DeleteShipmentAsync(int id);
    }
}
