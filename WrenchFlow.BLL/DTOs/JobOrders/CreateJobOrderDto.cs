using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.JobOrders;

public class CreateJobOrderDto
{
    [Range(1, int.MaxValue)]
    public int VehicleId { get; set; }

    [Required, StringLength(4000)]
    public string InitialComplaint { get; set; } = string.Empty;
}