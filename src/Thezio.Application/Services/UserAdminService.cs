using Thezio.Application.Abstractions.Persistence;
using Thezio.Application.Abstractions.Security;
using Thezio.Application.Common;
using Thezio.Application.DTOs;
using Thezio.Application.Mapping;
using Thezio.Application.Services.Interfaces;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Application.Services;

public class UserAdminService : IUserAdminService
{
    private readonly IUserRepository _users;
    private readonly IStudentRepository _students;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _unitOfWork;

    public UserAdminService(IUserRepository users, IStudentRepository students, IPasswordHasher hasher, IUnitOfWork unitOfWork)
    {
        _users = users;
        _students = students;
        _hasher = hasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<UserListItemDto>> ListAsync(CancellationToken ct = default) =>
        (await _users.ListWithProfilesAsync(ct)).Select(u => u.ToListItemDto()).ToList();

    public async Task<UserFormDto?> GetForEditAsync(int userId, CancellationToken ct = default) =>
        (await _users.GetWithProfileAsync(userId, ct))?.ToFormDto();

    public async Task<ServiceResult<int>> CreateAsync(UserFormDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Password))
            return ServiceResult<int>.Failure("A password is required for new accounts.");

        var validation = await ValidateAsync(dto, null, null, ct);
        if (!validation.Succeeded) return ServiceResult<int>.Failure(validation.Error!);

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Role = dto.Role,
            PasswordHash = _hasher.Hash(dto.Password)
        };
        ApplyProfile(user, dto);

        await _users.AddAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult<int>.Success(user.Id);
    }

    public async Task<ServiceResult> UpdateAsync(UserFormDto dto, CancellationToken ct = default)
    {
        var user = await _users.GetWithProfileAsync(dto.Id, ct);
        if (user is null) return ServiceResult.Failure("User not found.");
        if (user.Role != dto.Role) return ServiceResult.Failure("The role of an existing account cannot be changed.");

        var validation = await ValidateAsync(dto, user.Id, user.Student?.Id, ct);
        if (!validation.Succeeded) return validation;

        user.FullName = dto.FullName.Trim();
        user.Email = dto.Email.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(dto.Password))
            user.PasswordHash = _hasher.Hash(dto.Password);
        ApplyProfile(user, dto);

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int userId, int currentUserId, CancellationToken ct = default)
    {
        if (userId == currentUserId) return ServiceResult.Failure("You cannot delete your own account.");

        var user = await _users.GetWithProfileAsync(userId, ct);
        if (user is null) return ServiceResult.Failure("User not found.");

        _users.Remove(user);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult.Success();
    }

    private async Task<ServiceResult> ValidateAsync(UserFormDto dto, int? userId, int? studentId, CancellationToken ct)
    {
        if (await _users.EmailExistsAsync(dto.Email.Trim().ToLowerInvariant(), userId, ct))
            return ServiceResult.Failure("Another account already uses this email.");

        switch (dto.Role)
        {
            case UserRole.Student:
                if (string.IsNullOrWhiteSpace(dto.StudentNumber) || string.IsNullOrWhiteSpace(dto.Specialization) || dto.Gpa is null)
                    return ServiceResult.Failure("Students need a student number, specialization and GPA.");
                if (await _students.StudentNumberExistsAsync(dto.StudentNumber.Trim(), studentId, ct))
                    return ServiceResult.Failure("This student number is already registered.");
                break;
            case UserRole.Professor:
                if (string.IsNullOrWhiteSpace(dto.Department))
                    return ServiceResult.Failure("Professors need a department.");
                break;
        }

        return ServiceResult.Success();
    }

    private static void ApplyProfile(User user, UserFormDto dto)
    {
        switch (dto.Role)
        {
            case UserRole.Student:
                user.Student ??= new Student();
                user.Student.StudentNumber = dto.StudentNumber!.Trim();
                user.Student.Specialization = dto.Specialization!.Trim();
                user.Student.Gpa = dto.Gpa!.Value;
                break;
            case UserRole.Professor:
                user.Professor ??= new Professor();
                user.Professor.Title = dto.Title?.Trim() ?? string.Empty;
                user.Professor.Department = dto.Department!.Trim();
                break;
        }
    }
}
