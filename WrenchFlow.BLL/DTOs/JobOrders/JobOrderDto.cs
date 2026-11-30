using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.JobOrders;

public class JobOrderDto
{
    public int JobOrderId { get; set; }

    public int VehicleId { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string VehicleDescription { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;

    public int ReceivedByUserId { get; set; }
    public string ReceivedByName { get; set; } = string.Empty;

    public string InitialComplaint { get; set; } = string.Empty;
    public JobOrderStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? CompletionDate { get; set; }
}