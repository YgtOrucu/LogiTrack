using Dapper;
using LogiTrack.Context;
using LogiTrack.Dtos;
using System.Data;

namespace LogiTrack.Services
{
    public class DashboardManager : IDashboardService
    {
        private readonly LogiTrackContext _logiTrackContext;

        public DashboardManager(LogiTrackContext logiTrackContext)
        {
            _logiTrackContext = logiTrackContext;
        }

        public async Task<DashboardViewModel> GetDashboardViewAsync()
        {
            var viewModel = new DashboardViewModel();

            string summaryQuery = @"
            SELECT COUNT(*) FROM Shipments WHERE IsDeleted = 0;
            
            SELECT COUNT(*) FROM Shipments WHERE IsDeleted = 0 AND CargoStatus = 'In Transit';
            
            SELECT COUNT(*) FROM Shipments WHERE IsDeleted = 0 AND CargoStatus = 'In Customs';
            
            SELECT COUNT(*) FROM Shipments 
            WHERE IsDeleted = 0 
              AND EstimatedDelivery < GETDATE() 
              AND CargoStatus NOT IN ('Delivered', 'Cancelled');
            
            SELECT COUNT(*) FROM Shipments 
            WHERE IsDeleted = 0 
              AND CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE);
            
            SELECT ISNULL(SUM(InsuranceValue), 0) FROM Shipments WHERE IsDeleted = 0;";


            string recentShipmentsQuery = @"
            SELECT TOP 10 
                Id, 
                TrackingNumber, 
                SenderName,
                SenderEmail,
                ReceiverName, 
                OriginCountry, 
                DestinationCountry, 
                TransportType, 
                Weight, 
                CargoStatus, 
                InsuranceValue, 
                EstimatedDelivery, 
                CreatedDate
            FROM Shipments
            WHERE IsDeleted = 0
            ORDER BY CreatedDate DESC;";

            var connection = _logiTrackContext.CreateConnection();



            if (connection.State == ConnectionState.Closed)
                connection.Open();

            using (var multi = await connection.QueryMultipleAsync(summaryQuery))
            {
                viewModel.Summary.TotalShipments = await multi.ReadFirstAsync<long>();
                viewModel.Summary.InTransit = await multi.ReadFirstAsync<long>();
                viewModel.Summary.InCustoms = await multi.ReadFirstAsync<long>();
                viewModel.Summary.Delayed = await multi.ReadFirstAsync<long>();
                viewModel.Summary.AddedToday = await multi.ReadFirstAsync<long>();
                viewModel.Summary.TotalInsuranceValue = await multi.ReadFirstAsync<decimal>();
            }

            var shipments = await connection.QueryAsync<ShipmentListDto>(recentShipmentsQuery);
            viewModel.RecentShipments = shipments.ToList();

            return viewModel;
        }
    }
}
