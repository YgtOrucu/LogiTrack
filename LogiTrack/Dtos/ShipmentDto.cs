using System.ComponentModel.DataAnnotations;

namespace LogiTrack.Dtos
{
    public class DashboardViewModel
    {
        public DashboardSummaryDto Summary { get; set; } = new();
        public List<ShipmentListDto> RecentShipments { get; set; } = new();
    }

    public class DashboardSummaryDto
    {
        public long TotalShipments { get; set; }
        public long InTransit { get; set; }
        public long InCustoms { get; set; }
        public long Delayed { get; set; }
        public long AddedToday { get; set; }
        public decimal TotalInsuranceValue { get; set; }
        public double InTransitRate =>
            TotalShipments > 0 ? Math.Round((double)InTransit / TotalShipments * 100, 1) : 0;
        public double DelayRate =>
            TotalShipments > 0 ? Math.Round((double)Delayed / TotalShipments * 100, 1) : 0;
    }
    public class ShipmentCrudDto
    {
        public int Id { get; set; }

        // ---- Gönderici ----
        [Required(ErrorMessage = "Gönderici adı zorunludur.")]
        [MaxLength(150)]
        public string SenderName { get; set; } = string.Empty;

        [Required, EmailAddress]
        [MaxLength(200)]
        public string SenderEmail { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string OriginCountry { get; set; } = string.Empty;

        // ---- Alıcı ----
        [Required(ErrorMessage = "Alıcı adı zorunludur.")]
        [MaxLength(150)]
        public string ReceiverName { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        [Phone]
        public string ReceiverPhone { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DestinationCountry { get; set; } = string.Empty;

        // ---- Kargo Detayları ----
        [Required]
        [MaxLength(50)]
        public string TrackingNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string TransportType { get; set; } = string.Empty;  // Air / Sea / Road / Rail

        [Required]
        [Range(0.001, 99999.999, ErrorMessage = "Ağırlık pozitif olmalıdır.")]
        public decimal Weight { get; set; }

        [Required]
        [MaxLength(50)]
        public string CargoStatus { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime EstimatedDelivery { get; set; }

        [Range(0, double.MaxValue)]
        public decimal InsuranceValue { get; set; }

        // ---- Sistem Alanları ----
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
    }
    public class ShipmentListDto
    {
        public int Id { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;
        public string OriginCountry { get; set; } = string.Empty;
        public string DestinationCountry { get; set; } = string.Empty;
        public string TransportType { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public string CargoStatus { get; set; } = string.Empty;
        public decimal InsuranceValue { get; set; }
        public DateTime EstimatedDelivery { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    public class ShipmentListQueryDto
    {
        public string? TrackingNumber { get; set; }
        public string? CargoStatus { get; set; }
        public string? OriginCountry { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public long TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public int TotalPages =>
            PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;
    }
    public class ShipmentFilterDto
    {
        public string? TrackingNumber { get; set; }
        public string? CargoStatus { get; set; }
        public string? OriginCountry { get; set; }
        public string? TransportType { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}