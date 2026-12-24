namespace Thezio.Web.Infrastructure;

public static class Roles
{
    public const string Student = "Student";
    public const string Professor = "Professor";
    public const string Admin = "Admin";
    public const string ProfessorOrAdmin = Professor + "," + Admin;
}
