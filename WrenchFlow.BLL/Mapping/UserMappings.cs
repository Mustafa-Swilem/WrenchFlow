using WrenchFlow.BLL.DTOs.Users;
using WrenchFlow.BLL.Enums;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL.Mapping;

public static class UserMappings
{
    public static UserDto ToDto(this User user) => new()
    {
        UserId = user.UserId,
        PersonId = user.PersonId,
        FirstName = user.Person.FirstName,
        LastName = user.Person.LastName,
        Phone = user.Person.Phone,
        Email = user.Person.Email,
        Address = user.Person.Address,
        NationalId = user.Person.NationalId,
        Username = user.Username,
        Role = Enum.Parse<UserRole>(user.Role),
        IsActive = user.IsActive,
        CreatedDate = user.CreatedDate,
        Specializations = user.UserSpecializations
            .Select(us => new UserSpecializationDto
            {
                SpecializationId = us.SpecializationId,
                SpecializationName = us.Specialization.SpecializationName,
                IsPrimary = us.IsPrimary
            })
            .ToList()
    };

    public static Person ToPerson(this CreateUserDto dto) => new()
    {
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        Phone = dto.Phone,
        Email = dto.Email,
        Address = dto.Address,
        NationalId = dto.NationalId,
        IsActive = true
    };

    public static void ApplyTo(this UpdateUserDto dto, User user)
    {
        user.Person.FirstName = dto.FirstName;
        user.Person.LastName = dto.LastName;
        user.Person.Phone = dto.Phone;
        user.Person.Email = dto.Email;
        user.Person.Address = dto.Address;
        user.Person.NationalId = dto.NationalId;
        user.Role = dto.Role!.Value.ToString();
    }
}