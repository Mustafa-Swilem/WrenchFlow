using System.Text.Json.Serialization;

namespace WrenchFlow.BLL.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FaultApprovalStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}