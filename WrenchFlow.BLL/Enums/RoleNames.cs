namespace WrenchFlow.BLL.Enums;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";
    public const string Technician = "Technician";
    public const string AdminOrReceptionist = Admin + "," + Receptionist;
    public const string AllStaff = Admin + "," + Receptionist + "," + Technician;
}