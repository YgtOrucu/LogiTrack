using LogiTrack.Dtos;

namespace LogiTrack.Services
{
    public interface IShipmentService
    {
        Task<PagedResult<ShipmentListDto>> GetPagedShipmentsAsync(ShipmentFilterDto filter);
    }
}
