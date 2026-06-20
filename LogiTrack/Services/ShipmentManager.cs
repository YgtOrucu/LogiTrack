using Dapper;
using LogiTrack.Context;
using LogiTrack.Dtos;
using System.Data;
using System.Text;

namespace LogiTrack.Services
{
    public class ShipmentManager : IShipmentService
    {
        private readonly LogiTrackContext _dbConnection;

        public ShipmentManager(LogiTrackContext dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<PagedResult<ShipmentListDto>> GetPagedShipmentsAsync(ShipmentFilterDto filter)
        {
            var pagedResult = new PagedResult<ShipmentListDto>
            {
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };

            var sb = new StringBuilder();
            var parameters = new DynamicParameters();

            sb.Append("WHERE IsDeleted = 0 ");

            if (!string.IsNullOrWhiteSpace(filter.TrackingNumber))
            {
                sb.Append("AND (TrackingNumber LIKE @SearchText OR SenderName LIKE @SearchText) ");
                parameters.Add("SearchText", $"%{filter.TrackingNumber.Trim()}%");
            }

            if (!string.IsNullOrWhiteSpace(filter.CargoStatus))
            {
                sb.Append("AND CargoStatus = @CargoStatus ");
                parameters.Add("CargoStatus", filter.CargoStatus);
            }

            if (!string.IsNullOrWhiteSpace(filter.OriginCountry))
            {
                sb.Append("AND OriginCountry = @OriginCountry ");
                parameters.Add("OriginCountry", filter.OriginCountry);
            }

            if (!string.IsNullOrWhiteSpace(filter.TransportType))
            {
                sb.Append("AND TransportType = @TransportType ");
                parameters.Add("TransportType", filter.TransportType);
            }

            int offset = (filter.PageNumber - 1) * filter.PageSize;
            parameters.Add("Offset", offset);
            parameters.Add("PageSize", filter.PageSize);

            string sqlQuery = $@"
                SELECT *, COUNT(*) OVER() AS TotalRecordCount
                FROM Shipments
                {sb}
                ORDER BY CreatedDate DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            var connection = _dbConnection.CreateConnection();

            if (connection.State == ConnectionState.Closed)
                connection.Open();

            var rows = (await connection.QueryAsync<dynamic>(sqlQuery, parameters)).ToList();

            if (rows.Any())
            {
                pagedResult.TotalCount = rows.First().TotalRecordCount;

                foreach (var row in rows)
                {
                    pagedResult.Items.Add(new ShipmentListDto
                    {
                        Id = row.Id,
                        TrackingNumber = row.TrackingNumber,
                        SenderName = row.SenderName,
                        SenderEmail = row.SenderEmail ?? "",
                        ReceiverName = row.ReceiverName,
                        OriginCountry = row.OriginCountry,
                        DestinationCountry = row.DestinationCountry,
                        TransportType = row.TransportType,
                        Weight = row.Weight,
                        CargoStatus = row.CargoStatus,
                        InsuranceValue = row.InsuranceValue,
                        EstimatedDelivery = row.EstimatedDelivery,
                        CreatedDate = row.CreatedDate
                    });
                }
            }

            return pagedResult;
        }
    }
}
