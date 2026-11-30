using WrenchFlow.BLL.DTOs.JobOrders;
using WrenchFlow.BLL.Enums;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class JobOrderMappings
{
    public static JobOrderDto ToDto(this JobOrder order) => new()
    {
        JobOrderId = order.JobOrderId,
        VehicleId = order.VehicleId,
        PlateNumber = order.Vehicle.PlateNumber,
        VehicleDescription = $"{order.Vehicle.Make} {order.Vehicle.Model} {order.Vehicle.Year}",
        CustomerId = order.Vehicle.CustomerId,
        CustomerName = $"{order.Vehicle.Customer.Person.FirstName} {order.Vehicle.Customer.Person.LastName}",
        ReceivedByUserId = order.ReceivedByUserId,
        ReceivedByName = $"{order.ReceivedByUser.Person.FirstName} {order.ReceivedByUser.Person.LastName}",
        InitialComplaint = order.InitialComplaint,
        Status = Enum.Parse<JobOrderStatus>(order.OrderStatus),
        CreatedDate = order.CreatedDate,
        CompletionDate = order.CompletionDate
    };
}