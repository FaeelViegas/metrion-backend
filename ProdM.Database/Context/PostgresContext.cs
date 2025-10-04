using System.Data;
using Npgsql;

namespace ProdM.Database.Context;

public class PostgresContext
{
    private static readonly PostgresContext instanciaPostgres = new PostgresContext();

    private PostgresContext()
    {
    }

    public static PostgresContext GetInstancia()
    {
        return instanciaPostgres;
    }

    private static string GetConnectionString()
    {
        string conn = Configuration.GetConnectionString();
        return conn;
    }

    public async Task<NpgsqlConnection> GetConn()
    {
        string conn = GetConnectionString();
        return new NpgsqlConnection(conn);
    }

    public static async Task<DataTable> GetSql(string pSQL)
    {
        using (NpgsqlConnection conexaoPostgres = await GetInstancia().GetConn())
        {
            try
            {
                // Console.WriteLine("Executando SQL: " + pSQL);
                await conexaoPostgres.OpenAsync();
                using var cmd = new NpgsqlCommand(pSQL, conexaoPostgres);
                using var da = new NpgsqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                // Console.WriteLine($"Resultado: {dt.Rows.Count} linhas encontradas");
                return dt;
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine("Erro ao executar consulta: " + ex.Message);
                return null;
            }
            finally
            {
                await conexaoPostgres.CloseAsync();
            }
        }
    }

    public static async Task<int> ExecuteSql(string pSQL)
    {
        using (NpgsqlConnection conexaoPostgres = await GetInstancia().GetConn())
        {
            try
            {
                await conexaoPostgres.OpenAsync();
                using var cmd = new NpgsqlCommand(pSQL, conexaoPostgres);
                return await cmd.ExecuteNonQueryAsync();
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine("Erro ao executar comando SQL: " + ex.Message);
                throw;
            }
            finally
            {
                await conexaoPostgres.CloseAsync();
            }
        }
    }
}