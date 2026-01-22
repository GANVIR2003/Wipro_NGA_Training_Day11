// See https://aka.ms/new-console-template for more information

using UserManagementSystem.Logging;
using UserManagementSystem.Services;
using Serilog;

class Program
{
    static void Main()
    {
        LoggerConfig.Configure();

        UserService service = new UserService();
        service.Register("admin", "Admin@123", "admin@mail.com");

        bool result = service.Authenticate("admin", "Admin@123");
        Console.WriteLine(result ? "Login Successful" : "Login Failed");

        Log.CloseAndFlush();
    }
}
