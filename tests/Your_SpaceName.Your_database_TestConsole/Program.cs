using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;

using Microsoft.Extensions.DependencyInjection;
using Microting.EntityFrameworkCore.MySql;
using Your_SpaceName.Data.Your_database_test.Context;
using Your_SpaceName.Data.Your_database_test.Entities;



namespace Testudines.Data.Identity.TestConsole;

internal static class Program
{
    internal static string? _ConnectionString;

    internal static DbContextOptions<Context_database_test>? _Context;
    private static async Task<int> Main()
    {
        try

        {
            // get configuration 
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            //- set  connection string
            _ConnectionString = configuration.GetConnectionString("ConnectionYour_database_test")
            ?? throw new InvalidOperationException("Connection string 'ItisConnection' not found.");
 
            if (string.IsNullOrWhiteSpace(_ConnectionString))
            {
                Console.Error.WriteLine("No se encontró ConnectionStrings:ItisConnection.");
                return 1;
            }
            // set context db
            _Context = new DbContextOptionsBuilder<Context_database_test>()
                .UseMySql(_ConnectionString, ServerVersion.AutoDetect(_ConnectionString))
                .Options;

            //----------------------------------------
            // querys 
            //----------------------------------------

            //-----------------------------------------
            //----------------------------------------
            Console.WriteLine("1 call method(the method say the model");

            var roles_1 = await GetRolesQueryAsync("SELECT * FROM Roles ");
            foreach (var role in roles_1)
            {
                Console.WriteLine($"role{role.Name}, {role.Description}");
            }
            Console.WriteLine("---------------------");
            //-----------------------------------------
            //----------------------------------------
            
            Console.WriteLine("2 More generic call using generic model");
            var roles_2 = await GetQueryAsync<Role>("SELECT * FROM Roles");
            foreach (var role in roles_2)
            {
                Console.WriteLine($"role{role.Name}, {role.Description}");
            }
            Console.WriteLine("---------------------");

            //----------------------------------------
            //----------------------------------------
             Console.WriteLine(" 3 call method without model");
            var roles = await GetRolesQueryAsync("SELECT * FROM Roles ");
        foreach (var role in roles)
        {
            Console.WriteLine($"role{role.Name}, {role.Description}");
        }
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine("La prueba de integración falló:");
            Console.WriteLine(exception.Message);
            Console.Error.WriteLine(exception.Message);

        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey(); // Detiene la ejecución hasta que pulses una tecla
        return (0);
    }


    public static async Task<List<T>> GetQueryAsync<T>(string sqlCommand) where T : class
    {
        ArgumentNullException.ThrowIfNull(_Context);

        await using var db = new Context_database_test(_Context);

        // db.Set<T>() reemplaza a db.Roles, db.Users, etc., según el tipo T que le pases
        return await db.Set<T>()
            .FromSqlRaw(sqlCommand)
            .ToListAsync();
    }

    public static async Task<List<Role>> GetRolesQueryAsync(string sqlCommand)
    {
        // Validación rápida para evitar advertencias de nulabilidad en .NET 10
        ArgumentNullException.ThrowIfNull(_Context);

        // Creas una instancia limpia del DbContext para esta consulta y la liberas al terminar
        await using var db = new Context_database_test(_Context);

        // EF Core abre y cierra la conexión automáticamente al ejecutar ToListAsync()
        return await db.Roles
            .FromSqlRaw(sqlCommand)
            .ToListAsync();
    }

    public static async Task RunQueryNoModelAsync(string sqlCommand)
    {
        ArgumentNullException.ThrowIfNull(_Context);

        await using var db = new Context_database_test(_Context);

        // Abrimos la conexión manualmente porque usaremos un comando ADO.NET directo
        await db.Database.OpenConnectionAsync();

        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = sqlCommand;

        // Ejecutamos la lectura genérica
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            // reader.FieldCount tiene el número total de columnas de esa fila
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string nombreColumna = reader.GetName(i);
                object valor = reader[i]; // o reader.GetValue(i)

                Console.WriteLine($"{nombreColumna}: {valor}");
            }
            Console.WriteLine("--------------------");
        }
    }




}
