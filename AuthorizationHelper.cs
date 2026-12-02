namespace ApexPay;

internal static class AuthorizationHelper
{
    public static void RequireAuthenticated()
    {
        if (!Session.IsLoggedIn)
            throw new UnauthorizedAccessException("You must be logged in.");
    }

    public static void RequireAdmin()
    {
        RequireAuthenticated();

        if (Session.Role != "Admin")
            throw new UnauthorizedAccessException("Administrator access is required.");
    }

    public static void RequireEmployeeOwner(int employeeId)
    {
        RequireAuthenticated();

        if (Session.Role != "Employee")
            throw new UnauthorizedAccessException("Employee access is required.");

        if (employeeId != Session.EmployeeId)
            throw new UnauthorizedAccessException(
                "You cannot access another employee's information.");
    }

    public static void RequireAdminOrEmployeeOwner(int employeeId)
    {
        RequireAuthenticated();

        if (Session.Role == "Admin")
            return;

        if (Session.Role == "Employee" &&
            employeeId == Session.EmployeeId)
        {
            return;
        }

        throw new UnauthorizedAccessException(
            "You cannot access another employee's information.");
    }

    public static void RequireOwnEmployeeRecord(int employeeId)
    {
        RequireAuthenticated();

        if ((Session.Role != "Admin" && Session.Role != "Employee") ||
            employeeId <= 0 || employeeId != Session.EmployeeId)
        {
            throw new UnauthorizedAccessException(
                "You can only access your own employee records.");
        }
    }

    public static void RequireAdminIssuer(int issuedBy)
    {
        RequireAdmin();

        if (issuedBy == 0)
            throw new UnauthorizedAccessException(
                "The bootstrap administrator cannot issue payroll.");

        if (issuedBy != Session.EmployeeId)
            throw new UnauthorizedAccessException(
                "The payroll issuer must be the currently logged-in administrator.");
    }
}