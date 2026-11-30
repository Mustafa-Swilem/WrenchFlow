using Microsoft.AspNetCore.Identity;
using WrenchFlow.BLL.DTOs.Users;
using WrenchFlow.BLL.Enums;
using WrenchFlow.BLL.Exceptions;
using WrenchFlow.BLL.Mapping;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;
using WrenchFlow.DAL.Repositories.Interfaces;

namespace WrenchFlow.BLL.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IPersonRepository _people;
    private readonly IGenericRepository<Specialization> _specializations;
    private readonly IPasswordHasher<User> _hasher;

    public UserService(
        IUserRepository users,
        IPersonRepository people,
        IGenericRepository<Specialization> specializations,
        IPasswordHasher<User> hasher)
    {
        _users = users;
        _people = people;
        _specializations = specializations;
        _hasher = hasher;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var list = await _users.GetAllWithDetailsAsync();
        return list.Select(u => u.ToDto()).ToList();
    }

    public async Task<UserDto> GetByIdAsync(int id)
    {
        var user = await _users.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"User {id} not found.");
        return user.ToDto();
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var username = dto.Username.Trim();

        if (await _users.UsernameExistsAsync(username))
            throw new BusinessRuleException("This username is already taken.");

        var person = await _people.GetByPhoneOrNationalIdAsync(dto.Phone, dto.NationalId);

        if (person?.User != null)
            throw new BusinessRuleException("This person already has a user account.");

        person ??= dto.ToPerson();

        var user = new User
        {
            Person = person,
            Username = username,
            Role = dto.Role!.Value.ToString(),
            IsActive = true
        };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        var saved = await _users.GetByIdWithDetailsAsync(user.UserId);
        return saved!.ToDto();
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _users.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"User {id} not found.");

        var existing = await _people.GetByPhoneOrNationalIdAsync(dto.Phone, dto.NationalId);
        if (existing != null && existing.PersonId != user.PersonId)
            throw new BusinessRuleException("This phone or national ID belongs to another person.");

        dto.ApplyTo(user);
        await _users.SaveChangesAsync();

        return user.ToDto();
    }

    public async Task DeactivateAsync(int id)
    {
        var user = await _users.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"User {id} not found.");

        user.IsActive = false;
        await _users.SaveChangesAsync();
    }

    public async Task<UserDto> SetSpecializationsAsync(int id, SetUserSpecializationsDto dto)
    {
        var user = await _users.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"User {id} not found.");

        if (user.Role != nameof(UserRole.Technician))
            throw new BusinessRuleException("Only technicians can have specializations.");

        var inputs = dto.Specializations;

        if (inputs.GroupBy(i => i.SpecializationId).Any(g => g.Count() > 1))
            throw new BusinessRuleException("Duplicate specializations in the request.");

        if (inputs.Count(i => i.IsPrimary) > 1)
            throw new BusinessRuleException("Only one primary specialization is allowed.");

        var ids = inputs.Select(i => i.SpecializationId).ToList();
        var found = await _specializations.FindAsync(s => ids.Contains(s.SpecializationId));
        if (found.Count != ids.Count)
            throw new NotFoundException("One or more specializations were not found.");

        // احذف اللي مش في القائمة الجديدة
        foreach (var old in user.UserSpecializations
                     .Where(us => !ids.Contains(us.SpecializationId)).ToList())
            user.UserSpecializations.Remove(old);

        // عدّل الموجود أو أضف الجديد
        foreach (var input in inputs)
        {
            var current = user.UserSpecializations
                .FirstOrDefault(us => us.SpecializationId == input.SpecializationId);

            if (current != null)
                current.IsPrimary = input.IsPrimary;
            else
                user.UserSpecializations.Add(new UserSpecialization
                {
                    SpecializationId = input.SpecializationId,
                    IsPrimary = input.IsPrimary
                });
        }

        await _users.SaveChangesAsync();

        var reloaded = await _users.GetByIdWithDetailsAsync(id);
        return reloaded!.ToDto();
    }
}