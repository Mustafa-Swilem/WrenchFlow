using System.ComponentModel.DataAnnotations;

namespace WrenchFlow.BLL.DTOs.JobOrders;

public class UpdateJobOrderDto
{
    [Required, StringLength(4000)]
    public string InitialComplaint { get; set; } = string.Empty;
}