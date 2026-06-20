using Dapper;
using LogiTrack.Context;
using LogiTrack.Dtos;

namespace LogiTrack.Services
{
    public class OperationManager : IOperationService
    {
        private readonly LogiTrackContext _context;
        public OperationManager(LogiTrackContext context)
        {
            _context = context;
        }

        public async Task<List<ShipmentCrudDto>> GetTop7ShipmentsAsync()
        {
            using var connection = _context.CreateConnection();
            string query = @"
                SELECT TOP 7 * FROM Shipments 
                WHERE IsDeleted = 0 
                ORDER BY CreatedDate";

            var result = await connection.QueryAsync<ShipmentCrudDto>(query);
            return result.ToList();
        }

        public async Task<bool> CreateShipmentAsync(ShipmentCrudDto dto)
        {
            using var connection = _context.CreateConnection();
            string insertQuery = @"
                INSERT INTO Shipments 
                (SenderName, SenderEmail, OriginCountry, ReceiverName, ReceiverPhone, DestinationCountry, 
                 TrackingNumber, TransportType, Weight, CargoStatus, Description, EstimatedDelivery, InsuranceValue, CreatedDate, IsDeleted)
                VALUES 
                (@SenderName, @SenderEmail, @OriginCountry, @ReceiverName, @ReceiverPhone, @DestinationCountry, 
                 @TrackingNumber, @TransportType, @Weight, @CargoStatus, @Description, @EstimatedDelivery, @InsuranceValue, @CreatedDate, @IsDeleted)";

            int affectedRows = await connection.ExecuteAsync(insertQuery, dto);
            return affectedRows > 0;
        }
        public async Task<bool> UpdateShipmentAsync(ShipmentCrudDto dto)
        {
            using var connection = _context.CreateConnection();
            string updateQuery = @"
                UPDATE Shipments 
                SET SenderName = @SenderName,
                    SenderEmail = @SenderEmail,
                    OriginCountry = @OriginCountry,
                    ReceiverName = @ReceiverName,
                    ReceiverPhone = @ReceiverPhone,
                    DestinationCountry = @DestinationCountry,
                    TrackingNumber = @TrackingNumber,
                    TransportType = @TransportType,
                    Weight = @Weight,
                    CargoStatus = @CargoStatus,
                    Description = @Description,
                    EstimatedDelivery = @EstimatedDelivery,
                    InsuranceValue = @InsuranceValue
                WHERE Id = @Id AND IsDeleted = 0";

            int affectedRows = await connection.ExecuteAsync(updateQuery, dto);
            return affectedRows > 0;
        }
        public async Task<bool> DeleteShipmentAsync(int id)
        {
            using var connection = _context.CreateConnection();
            string deleteQuery = "UPDATE Shipments SET IsDeleted = 1 WHERE Id = @Id";

            int affectedRows = await connection.ExecuteAsync(deleteQuery, new { Id = id });
            return affectedRows > 0;
        }
    }
}
