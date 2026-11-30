using System.ComponentModel.DataAnnotations;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.JobOrders;

public class ChangeJobOrderStatusDto
{
    [Required]
    public JobOrderStatus? Status { get; set; }
}