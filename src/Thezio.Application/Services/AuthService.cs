using Thezio.Application.Abstractions.Persistence;
using Thezio.Application.Abstractions.Security;
using Thezio.Application.Common;
using Thezio.Application.DTOs;
using Thezio.Application.Services.Interfaces;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IStudentRepository _students;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(IUserRepository users, IStudentRepository students, IPasswordHasher hasher, IUnitOfWork unitOfWork)
    {
        _users = users;
        _students = students;
        _hasher = hasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<AuthenticatedUserDto>> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await _users.GetByEmailAsync(dto.Email.Trim(), ct);
        if (user is null || !_hasher.Verify(user.PasswordHash, dto.Password))
            return ServiceResult<AuthenticatedUserDto>.Failure("Invalid email or password.");

        return ServiceResult<AuthenticatedUserDto>.Success(ToDto(user));
    }

    public async Task<ServiceResult<AuthenticatedUserDto>> RegisterStudentAsync(RegisterStudentDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _users.EmailExistsAsync(email, null, ct))
            return ServiceResult<AuthenticatedUserDto>.Failure("An account with this email already exists.");
        if (await _students.StudentNumberExistsAsync(dto.StudentNumber.Trim(), null, ct))
            return ServiceResult<AuthenticatedUserDto>.Failure("This student number is already registered.");

        var user = new User
        {
            Email = email,
            FullName = dto.FullName.Trim(),
            Role = UserRole.Student,
            PasswordHash = _hasher.Hash(dto.Password),
            Student = new Student
            {
                StudentNumber = dto.StudentNumber.Trim(),
                Specialization = dto.Specialization.Trim(),
                Gpa = dto.Gpa
            }
        };

        await _users.AddAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return ServiceResult<AuthenticatedUserDto>.Success(ToDto(user));
    }

    private static AuthenticatedUserDto ToDto(User u) => new(u.Id, u.Email, u.FullName, u.Role);
}
