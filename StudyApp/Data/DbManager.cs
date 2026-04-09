using System.Data;
using Microsoft.Data.SqlClient;

namespace StudyApp.Data;

public sealed class DbManager
{
    public SqlConnection CreateConnection() => new(AppConfiguration.ConnectionString);

    public async Task<DataTable> ReadTableAsync(SqlCommand command, CancellationToken cancellationToken = default)
    {
        await using var connection = CreateConnection();
        command.Connection = connection;
        await connection.OpenAsync(cancellationToken);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public async Task<int> ExecuteAsync(SqlCommand command, CancellationToken cancellationToken = default)
    {
        await using var connection = CreateConnection();
        command.Connection = connection;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<object?> ScalarAsync(SqlCommand command, CancellationToken cancellationToken = default)
    {
        await using var connection = CreateConnection();
        command.Connection = connection;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteScalarAsync(cancellationToken);
    }
}
