using Thezio.Application.DTOs;
using Thezio.Domain.Entities;
using Thezio.Domain.Enums;

namespace Thezio.Application.Mapping;

public static class DtoMappings
{
    public static string DisplayName(this Professor p) =>
        string.IsNullOrWhiteSpace(p.Title) ? p.User.FullName : $"{p.Title} {p.User.FullName}";

    public static TopicSummaryDto ToSummaryDto(this Topic t) => new(
        t.Id, t.Title, t.Professor.DisplayName(), t.Professor.Department, t.Slots, t.Applications.Count, t.Status);

    public static TopicDetailsDto ToDetailsDto(this Topic t) => new(
        t.Id, t.Title, t.Description, t.RequiredSkills, t.Slots, t.Status, t.ProfessorId,
        t.Professor.DisplayName(), t.Professor.Department, t.Applications.Count, t.CreatedAt);

    public static TopicFormDto ToFormDto(this Topic t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        RequiredSkills = t.RequiredSkills,
        Slots = t.Slots,
        Status = t.Status
    };

    public static StudentApplicationDto ToStudentDto(this TopicApplication a) => new(
        a.Id, a.TopicId, a.Topic.Title, a.Topic.Professor.DisplayName(), a.PreferenceRank, a.Motivation, a.Status, a.CreatedAt);

    public static ApplicantDto ToApplicantDto(this TopicApplication a) => new(
        a.Id, a.TopicId, a.Topic.Title, a.Student.User.FullName, a.Student.StudentNumber, a.Student.Gpa,
        a.PreferenceRank, a.Motivation, a.ProfessorScore, a.Status);

    public static UserListItemDto ToListItemDto(this User u) => new(
        u.Id, u.FullName, u.Email, u.Role,
        u.Role switch
        {
            UserRole.Student when u.Student is not null =>
                $"{u.Student.StudentNumber} · {u.Student.Specialization} · GPA {u.Student.Gpa:0.00}",
            UserRole.Professor when u.Professor is not null =>
                $"{u.Professor.Title} · {u.Professor.Department}",
            _ => "Administrator"
        });

    public static UserFormDto ToFormDto(this User u) => new()
    {
        Id = u.Id,
        FullName = u.FullName,
        Email = u.Email,
        Role = u.Role,
        StudentNumber = u.Student?.StudentNumber,
        Specialization = u.Student?.Specialization,
        Gpa = u.Student?.Gpa,
        Title = u.Professor?.Title,
        Department = u.Professor?.Department
    };
}
