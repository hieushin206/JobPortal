namespace Model;

/// <summary>Các vai trò trong hệ thống. Giá trị trùng cột vai_tro và claim "role" trong token JWT.</summary>
public static class VaiTro
{
    public const string Admin = "Admin";
    public const string Employer = "Employer";
    public const string Applicant = "Applicant";

    /// <summary>Hai vai trò cách nhau bằng dấu phẩy nghĩa là "một trong hai" (phép HOẶC).</summary>
    public const string AdminHoacEmployer = Admin + "," + Employer;
}