using System.ComponentModel.DataAnnotations;
using WrenchFlow.BLL.Enums;

namespace WrenchFlow.BLL.DTOs.Payments;

public class CreatePaymentDto
{
    [Range(0.01, 1_000_000_000)]
    public decimal Amount { get; set; }

    [Required]
    public PaymentMethod? PaymentMethod { get; set; }

    [Required]
    public PaymentType? PaymentType { get; set; }
}