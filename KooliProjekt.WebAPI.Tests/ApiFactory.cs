using System.IO;
using KooliProjekt.WebAPI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace KooliProjekt.WebAPI.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(),
        "kooliprojekt-tests-" + Guid.NewGuid().ToString("N") + ".db");

    public ApiFactory()
    {
        Environment.SetEnvironmentVariable("UseSqlite", "true");
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "Data Source=" + _databasePath);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("UseSqlite", "true");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Data Source=" + _databasePath);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing || !File.Exists(_databasePath))
        {
            return;
        }

        try
        {
            File.Delete(_databasePath);
        }
        catch (IOException)
        {
        }
    }
}
