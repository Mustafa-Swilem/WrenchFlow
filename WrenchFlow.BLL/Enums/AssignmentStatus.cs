using System.Text.Json.Serialization;

namespace WrenchFlow.BLL.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AssignmentStatus
{
    InProgress,
    Completed,
    Cancelled
}