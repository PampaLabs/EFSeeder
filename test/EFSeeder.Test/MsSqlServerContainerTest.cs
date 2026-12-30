using Testcontainers.MsSql;

namespace EFSeeder.Test;

public class MsSqlServerContainerTest : IAsyncLifetime
{
    const string image = "mcr.microsoft.com/mssql/server";
    const string tag = "2022-CU26-ubuntu-22.04";

    private readonly MsSqlContainer _msSqlContainer
        = new MsSqlBuilder($"{image}:{tag}").Build();

    protected MsSqlContainer MsSqlContainer => _msSqlContainer;

    public Task InitializeAsync()
        => _msSqlContainer.StartAsync();

    public Task DisposeAsync()
        => _msSqlContainer.DisposeAsync().AsTask();
}