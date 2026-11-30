using System.Text.Json.Serialization;

namespace WrenchFlow.BLL.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JobOrderStatus
{
    Open,
    InProgress,
    Completed,
    Cancelled
}