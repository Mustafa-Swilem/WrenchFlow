using System.Text.Json.Serialization;

namespace WrenchFlow.BLL.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InvoiceStatus
{
    Unpaid,
    PartiallyPaid,
    Paid
}