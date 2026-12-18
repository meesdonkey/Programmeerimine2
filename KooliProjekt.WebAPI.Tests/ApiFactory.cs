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

    private readonly string _filesRoot = Path.Combine(
        Path.GetTempPath(),
        "kooliprojekt-files-" + Guid.NewGuid().ToString("N"));

    public ApiFactory()
    {
        Directory.CreateDirectory(_filesRoot);
        Environment.SetEnvironmentVariable("UseSqlite", "true");
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "Data Source=" + _databasePath);
        Environment.SetEnvironmentVariable("FilesRoot", _filesRoot);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("UseSqlite", "true");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Data Source=" + _databasePath);
        builder.UseSetting("FilesRoot", _filesRoot);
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

        try
        {
            if (Directory.Exists(_filesRoot))
            {
                Directory.Delete(_filesRoot, true);
            }
        }
        catch (IOException)
        {
        }
    }
}
