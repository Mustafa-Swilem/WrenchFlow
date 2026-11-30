using System.Text.Json.Serialization;

namespace WrenchFlow.BLL.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole
{
    Admin,
    Receptionist,
    Technician
}