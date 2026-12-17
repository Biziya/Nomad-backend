using Dapper;
using Microsoft.Extensions.Configuration;
using Nomad.Data;
using Npgsql;

namespace Nomad.Tests;

/// <summary>
/// The throwaway nomad_test database, from user secrets
/// (ConnectionStrings:NomadTest) or the env var
/// ConnectionStrings__NomadTest. Tests needing it skip when it is unset.
/// </summary>
public static class TestDatabase
{
    public static readonly string? ConnectionString = new ConfigurationBuilder()
        .AddUserSecrets(typeof(TestDatabase).Assembly, optional: true)
        .AddEnvironmentVariables()
        .Build()
        .GetConnectionString("NomadTest");

    /// <summary>Empties nomad_test. Refuses any database not named *_test.</summary>
    public static async Task<Database> ResetAsync()
    {
        var name = new NpgsqlConnectionStringBuilder(ConnectionString).Database;
        if (name is null || !name.EndsWith("_test", StringComparison.Ordinal))
            throw new InvalidOperationException("Tests only wipe a database whose name ends in _test, not " + name);

        var database = new Database(ConnectionString!);
        await using var connection = await database.OpenAsync();
        await connection.ExecuteAsync("DROP SCHEMA public CASCADE; CREATE SCHEMA public;");
        return database;
    }
}

/// <summary>A test that needs nomad_test; skipped when it is not configured.</summary>
public sealed class DatabaseFactAttribute : FactAttribute
{
    public DatabaseFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(TestDatabase.ConnectionString))
            Skip = "Set ConnectionStrings:NomadTest (see README) to run database tests.";
    }
}

/// <summary>Database tests share one database, so they never run in parallel.</summary>
[CollectionDefinition("database", DisableParallelization = true)]
public sealed class DatabaseCollection;
