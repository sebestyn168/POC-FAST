using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
using System.Text;

namespace FAST.POC.DAL;

/// <summary>
/// Cette factory est utilisée par EF lors des Add-Migration et Update-Database
/// => cela ne peut pas fonctionner au runtime
/// </summary>
/// <typeparam name="TContext"></typeparam>
public abstract class BaseDesignTimeContextFactory<TContext> :
    IDesignTimeDbContextFactory<TContext> where TContext : DbContext
{
    protected abstract TContext CreateDbContext(DbContextOptions<TContext> options);

    protected abstract string? Schema { get; }

    public TContext CreateDbContext(string[] args)
    {
        var dbSource = System.Environment.GetEnvironmentVariable("DbSource");
        var dbCatalogue = System.Environment.GetEnvironmentVariable("DbCatalog");
        var dbUser = System.Environment.GetEnvironmentVariable("DbUser");
        var dbPwd = System.Environment.GetEnvironmentVariable("DbPwd");

        //===============================================================================
        // Pour les add-migration et update-database depuis Visual Studio
        if (dbSource is not null && dbCatalogue is not null && String.IsNullOrWhiteSpace(dbUser))
        {
            Console.WriteLine($"DbSource {dbSource}");
            Console.WriteLine($"DbCatalog {dbCatalogue}");
            var connectionString = GetConnectionString(dbSource, dbCatalogue);

            var context = CreateDbContext(connectionString);
            context.Database.SetCommandTimeout(600);
            return context;
        }

        //===============================================================================
        // Pour les releases dans Azure
        if (dbSource is not null && dbCatalogue is not null && dbUser is not null && dbPwd is not null)
        {
            Console.WriteLine($"DbSource {dbSource}");
            Console.WriteLine($"DbCatalog {dbCatalogue}");
            Console.WriteLine($"DbUser {dbUser}");
            Console.WriteLine($"DbPwd {dbPwd}");
            var connectionString = GetConnectionString(dbSource, dbCatalogue, dbUser, dbPwd);

            var context = CreateDbContext(connectionString);
            context.Database.SetCommandTimeout(600);
            return context;
        }

        throw new Exception(GetEnvironmentConfigurationRequirement());
    }

    private static string GetConnectionString(string dbSource, string dbCatalogue, string? dbUser = null, string? dbPwd = null)
    {
        if (dbUser is not null && dbPwd is null) throw new Exception("dbPwd is required with dbUser");
        if (dbUser is null && dbPwd is not null) throw new Exception("dbUser is required with dbPwd");

        var builder = new DbConnectionStringBuilder();
        builder["Data Source"] = dbSource;
        builder["Initial Catalog"] = dbCatalogue;
        builder["Integrated Security"] = dbUser is null ? true : false;
        if (dbUser is not null) builder["User ID"] = dbUser;
        if (dbPwd is not null) builder["Password"] = dbPwd;
        builder["TrustServerCertificate"] = true;
        builder["Encrypt"] = true;

        var connectionString = builder.ConnectionString;
        return connectionString;
    }

    private TContext CreateDbContext(string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentException(
                            $"{nameof(connectionString)} is null or empty.",
                            nameof(connectionString));
        }

        var optionsBuilder = new DbContextOptionsBuilder<TContext>();

        Console.WriteLine($"ConnectionString: {connectionString}");
        Console.WriteLine($"Schema: {Schema ?? "null"}");

        if (Schema == null)
        {
            optionsBuilder.UseSqlServer(connectionString, b => b.EnableRetryOnFailure(3));
        }
        else
        {
            optionsBuilder.UseSqlServer(
                connectionString,
                option =>
                {
                    option.MigrationsHistoryTable($"MigrationsHistory_{Schema}", "_ef");
                    option.EnableRetryOnFailure(3);
                });
        }

        optionsBuilder.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));

        var options = optionsBuilder.Options;

        return CreateDbContext(options);
    }

    private static string GetEnvironmentConfigurationRequirement()
    {
        var strBuilder = new StringBuilder();
        strBuilder.AppendLine();
        strBuilder.AppendLine("*************************************************************************************");
        strBuilder.AppendLine("Impossible de créer un context de données sans les détails de la chaîne de connexion.");
        strBuilder.AppendLine("*************************************************************************************");
        strBuilder.AppendLine("Pour les commandes Add-Migration / Update-Database dans VS précisez les variables DbSource et DbCatalog");
        strBuilder.AppendLine("$env:DbSource='(local)\\MSSQL2017'");
        strBuilder.AppendLine("$env:DbCatalog=' ... '");
        strBuilder.AppendLine("Pour la release dans Azure, précisez en plus les credentials d'un user habilité à modifier le schema");
        strBuilder.AppendLine("$env:DbUser=' ... '");
        strBuilder.AppendLine("$env:DbPwd=' ... '");
        return strBuilder.ToString();
    }
}
