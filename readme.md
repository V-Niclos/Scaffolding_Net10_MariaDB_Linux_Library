------

# Scaffolding Guide with MySQL or MariaDB (.NET 10)

*Updated 2026-11-25. Use this guide with caution.*



This guide explains how to create a library that uses ASP.NET Core with a MySQL or MariaDB database through the Microting Entity Framework Core provider. It covers database setup, migrations, and development integration tests using Blazor and a console application.

> You can find sample test projects in the `tests` folder.

## 1. Requirements

- Windows 11, optionally with WSL
- Visual Studio 2026 and the .NET 10 SDK
- A reachable MySQL or MariaDB server
- A new class library project
- The Microting MySQL provider
- Replace the default values in this guide with your own values.



| Parameter                   | Default                                | Custom values | Check |
| --------------------------- | -------------------------------------- | ------------- | ----- |
| Space Name Root             | Your_SpaceName                         |               | ☐     |
| Database Name               | your_database_test                     |               | ☐     |
| Project Library Name        | Your_SpaceName.Data.Your_database_test |               | ☐     |
| Sql Host                    | localhost                              |               | ☐     |
| Sql Host Port               | 3306                                   |               | ☐     |
| Sql user                    | Your_user                              |               | ☐     |
| SQL Password                | Your_passwod                           |               | ☐     |
| Context                     | Context_database_test                  |               | ☐     |
| Test Integration in Blazor  | Your_SpaceName.TestBlazor              |               | ☐     |
| Test Integration in Console | Your_SpaceName.TestConsole             |               | ☐     |

**Note**:

If you want to use an existing database, update the parameters accordingly. You can also follow this guide without changing them if you create the following user and database on your database server:


1. Create a user named `Your_user` with the password `your_password`.

2. Grant this user access to the test database.

3. Create the test database by running the following SQL script:

   

```
-- --------------------------------------------------------------------
-- CREATE MyDbTest database, and seed some samples
-- --------------------------------------------------------------------
-- MariaDB / MySql test database for component-level data access tests.
-- Safe to run more than once: existing database data is not dropped or overwritten.
-- WARNING: This is a lightweight application test schema, not the ASP.NET Core
-- Identity schema. For ASP.NET Core Identity, create its tables with EF migrations.
-- Note: this line are commented DROP DATABASE IF EXISTS your_database_name; `MyDbTest` 
-- --------------------------------------------------------------------
-- --------------------------------------------------------------------
-- DROP DATABASE IF EXISTS your_database_name; `your_database_test` 
CREATE DATABASE IF NOT EXISTS `MyDbTest`
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE `your_database_test`;

-- Users and roles ------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `Users` (
    `Id` INT NOT NULL AUTO_INCREMENT,
    `UserName` VARCHAR(50) NOT NULL,
    `Email` VARCHAR(254) NOT NULL,
    `DisplayName` VARCHAR(100) NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT TRUE,
    `CreatedAtUtc` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UX_Users_UserName` (`UserName`),
    UNIQUE KEY `UX_Users_Email` (`Email`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `Roles` (
    `Id` INT NOT NULL AUTO_INCREMENT,
    `Name` VARCHAR(50) NOT NULL,
    `Description` VARCHAR(200) NULL,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UX_Roles_Name` (`Name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `UserRoles` (
    `UserId` INT NOT NULL,
    `RoleId` INT NOT NULL,
    PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_UserRoles_Users` FOREIGN KEY (`UserId`)
        REFERENCES `Users` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_UserRoles_Roles` FOREIGN KEY (`RoleId`)
        REFERENCES `Roles` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Lookup data and tasks ------------------------------------------------------

CREATE TABLE IF NOT EXISTS `TodoStatuses` (
    `Id` TINYINT UNSIGNED NOT NULL,
    `Name` VARCHAR(30) NOT NULL,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UX_TodoStatuses_Name` (`Name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `TodoItems` (
    `Id` INT NOT NULL AUTO_INCREMENT,
    `Title` VARCHAR(150) NOT NULL,
    `Description` TEXT NULL,
    `StatusId` TINYINT UNSIGNED NOT NULL,
    `OwnerUserId` INT NULL,
    `DueDate` DATE NULL,
    `CreatedAtUtc` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAtUtc` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)
        ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`Id`),
    KEY `IX_TodoItems_StatusId` (`StatusId`),
    KEY `IX_TodoItems_OwnerUserId` (`OwnerUserId`),
    CONSTRAINT `FK_TodoItems_TodoStatuses` FOREIGN KEY (`StatusId`)
        REFERENCES `TodoStatuses` (`Id`),
    CONSTRAINT `FK_TodoItems_Users` FOREIGN KEY (`OwnerUserId`)
        REFERENCES `Users` (`Id`) ON DELETE SET NULL
) ENGINE=InnoDB;

-- Seed records. INSERT IGNORE keeps this script repeatable and preserves
-- existing rows with the same primary or unique keys.

INSERT IGNORE INTO `Users` (`Id`, `UserName`, `Email`, `DisplayName`, `IsActive`) VALUES
    (1, 'alice', 'alice@example.test', 'Alice Example', TRUE),
    (2, 'bob', 'bob@example.test', 'Bob Example', TRUE),
    (3, 'inactive', 'inactive@example.test', 'Inactive Example', FALSE);

INSERT IGNORE INTO `Roles` (`Id`, `Name`, `Description`) VALUES
    (1, 'admin', 'Administrator role for authorization tests'),
    (2, 'editor', 'Can create and update test content'),
    (3, 'user', 'Standard test user');

INSERT IGNORE INTO `UserRoles` (`UserId`, `RoleId`) VALUES
    (1, 1),
    (1, 2),
    (2, 3);

INSERT IGNORE INTO `TodoStatuses` (`Id`, `Name`) VALUES
    (1, 'Pending'),
    (2, 'InProgress'),
    (3, 'Completed');

INSERT IGNORE INTO `TodoItems`
    (`Id`, `Title`, `Description`, `StatusId`, `OwnerUserId`, `DueDate`) VALUES
    (1, 'Test list rendering', 'Verify that a component displays todo records.', 1, 1, '2030-01-15'),
    (2, 'Test status filter', 'Verify filtering by the InProgress status.', 2, 2, '2030-02-01'),
    (3, 'Test completed state', 'Verify completed items are displayed correctly.', 3, 1, NULL),
    (4, 'Unassigned task', 'Verify rendering when no user owns the task.', 1, NULL, NULL);

-- Quick checks ---------------------------------------------------------------

SELECT `Id`, `UserName`, `Email`, `IsActive` FROM `Users` ORDER BY `Id`;

SELECT
    t.`Id`, t.`Title`, s.`Name` AS `Status`, u.`UserName` AS `Owner`, t.`DueDate`
FROM `TodoItems` AS t
JOIN `TodoStatuses` AS s ON s.`Id` = t.`StatusId`
LEFT JOIN `Users` AS u ON u.`Id` = t.`OwnerUserId`
ORDER BY t.`Id`;

```

Note: If you encounter an error while copying and pasting the SQL, use the file [here](tests/MyDbTest._database_builid.sql).

## 2. Create the Class Library Project

In Visual Studio, create a **Blazor Web App** with these settings:

- Project  Name:  good  rule is  use <your_spacename>.Data.Database, in this tutorial use
  *Your_SpaceName.Data.Your_database_test*

- **Directory:** Use a short path to make the following steps easier, such as `/mnt/d/tests` or `D:/test`.

- Framework: **.NET 10.0**

  

## 3. Install NuGet packages

The template may add the SQL Server provider. Remove it if present.

In **Package Manager Console**:

Install compatible packages. `10.0.14` is an example EF Core patch version; use versions confirmed to work together with the Microting provider:

```powershell
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.14
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.14
dotnet add package Microting.EntityFrameworkCore.MySql --version 10.0.14
```

Check existing package references before adding them again. Do not mix EF Core patch versions (for example, EF Core packages at `10.0.14` and Identity EF Core at `10.0.15`) unless the provider documentation confirms that combination is supported.

### 3.1 Check and pin the .NET SDK (optional)

List installed SDKs:

```bash
dotnet --list-sdks
```

Confirm that a .NET 10 SDK is installed. To pin the SDK for the solution, run this from the solution directory and substitute an SDK version present on your machine:

```bash
dotnet new globaljson --sdk-version 10.0.404 --roll-forward latestFeature
```

`10.0.404` is an example SDK version. `global.json` controls SDK selection; it does not set the EF Core package version. `latestFeature` follows the .NET SDK roll-forward rules. Verify the generated `global.json` and ensure the selected SDK is installed.

### 3.2 Install the EF Core CLI tool (optional)

The SDK and `dotnet-ef` are separate. Install `dotnet-ef` using a version compatible with the EF Core packages above:

```bash
dotnet tool install --global dotnet-ef --version 10.0.14
```

If it is already installed, use `dotnet tool update --global dotnet-ef --version 10.0.14`. Check the result with:

```bash
dotnet ef --version
```

For WSL/Linux, install the .NET SDK using Microsoft's instructions for your distribution, then install `dotnet-ef` with the command above. The `dotnet-install.sh` script installs the SDK, not the EF Core CLI tool.

## 4. Configure the connection string

Create an `appsettings.json` file to configure the connection string. Use the template below and replace the values with your own. 



Is better set the name of 'connectionString' like this template *'Connection_<your_database>'*, if in future you have multiples database this help to avoid mistakes

```json
{
  "ConnectionStrings": {
    "Connection<your_database>": "Server=localhost;Port=3306;Database=your_database_test;User=Your_user;Password=Your_password;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```



## 5. Scaffold the database

Open a terminal and make sure you are in the project directory.

**Command parameter guidelines**

1. **`-OutputDir`:** Use `Entities` as the output folder for database entity classes, leaving a separate `Models` folder for custom models.
2. **`-ContextDir` and `-Context`:** Choose a context folder and class name that match your database.

3. Replace `your_database`, `your_user`, and `your_password` with your values.

```bash
Scaffold-DbContext "Server=localhost;Port=3306;Database=Your_database_test;User=Your_user;Password=Your_password;" Microting.EntityFrameworkCore.MySql -OutputDir Entities -ContextDir Context -Context Context_Your_database_test -DataAnnotations -Force
```

- **`-OutputDir Entities`:** Creates an `Entities` folder with one C# class for each database table.

- **`-ContextDir Context -Context ItisDbContext`:** Creates `ItisDbContext.cs` inside the `Context` folder.

- **`-DataAnnotations`:** Adds attributes such as `[Key]`, `[Required]`, and `[StringLength]` to properties.

- **`-Force`:** Overwrites the generated files when you rerun the command after changing a MySQL table.

- **`-NoOnConfiguring`:** Prevents the connection string from being written into the generated context.

  

## 6. Remove the connection string from `ItisDbContext.cs`

If you did not use the `-NoOnConfiguring` option when running `Scaffold-DbContext`, follow these steps:

For security, scaffolding may write the password inside the `OnConfiguring` method in `Context_database_test.cs`.

Open `/Context/Context_database_test.cs` and remove or comment out the entire `OnConfiguring` method so the library always gets the connection string from your Blazor application.

If you leave this connection string in place, it will override the connection string configured by applications that use the library.



csharp

```
    // TODO: REMOVE THIS CONNECTION STRING.
    /*
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=Your_database_test;user=Your_user;password=Your_password", Microsoft.EntityFrameworkCore.ServerVersion.Parse("11.8.6-mariadb"));
    */
```



------

## 7. Test Blazor integration (optional)

### 7.1 Connect the library to a Blazor application

Add a new Blazor Web App project to the solution with these settings:

 * Name: <Your_SpaceName.TestBlazor>
 * Framework: .Net 10
 * **Interactive render mode:** Server
 * **Interactivity location:** Global
 * **Include sample pages:** Selected (to use the template and reduce the amount of setup)

### 7.2 Add a reference to the library

- **Add a project reference.** In Solution Explorer, right-click **Dependencies** in your **Blazor** project, select **Add Project Reference**, and choose **`Testudines.Data.ITIS`**.

  

### 7.3 Configure the connection string in `appsettings.json`

**Add the second connection string.** Open `appsettings.json` in your Blazor project and add the `ITIS` connection alongside the Identity connection:

json

```
{
  "ConnectionStrings": {
       "ItisConnection": "Server=localhost;Port=3306;Database=ITIS;User=your_user;Password=your_password;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```





### 7.4 Register the connection and context in `Program.cs`

* Edit `Program.cs`.



* Add these `using` directives at the beginning:

```
using Microsoft.Extensions.DependencyInjection;
using Testudines.Data.ITIS;
using Testudines.Data.ITIS.Context;using Test_Blazor_Saffolding_Lib.Components;
```

* Add the following service registration before `var app = builder.Build();`:



```
var itisConnection = builder.Configuration.GetConnectionString("ItisConnection")
    ?? throw new InvalidOperationException("Connection string 'ItisConnection' not found.");

builder.Services.AddDbContextFactory<ItisDbContext>(options =>
    options.UseMySql(itisConnection, ServerVersion.AutoDetect(itisConnection)));
```

Use this code with care.

*(Note: Using `AddDbContextFactory` instead of `AddDbContext` is recommended in Blazor Server because it helps avoid concurrency issues when multiple components query the `ITIS` tables at the same time.)*

------

### 7.5 Example of using the library on a Blazor page

You can inject the factory into any `.razor` component in your application and query the existing `ITIS` tables:

Update the home page component:

```
@using Microsoft.EntityFrameworkCore
@using Testudines.Data.ITIS.Context
@using Testudines.Data.ITIS.Entities
@inject IDbContextFactory<ITISContext> DbFactory
@page "/"

<h5>Test sample integration library Testudines.Data.ITIS </h5>
@if (bLoading)
{
    <p>Loading...</p>
}
else if (dataRows != null && dataRows.Any())
{
    @foreach (var row in dataRows)
    {
        <br />
        @row.CompleteName
    }
}
else
{
    <p>No data found</p>
}

@code {
    private bool bLoading = true;
    // Main change: use List<TaxonomicUnit>? instead of DbSet<TaxonomicUnit>.
    private List<TaxonomicUnit>? dataRows;

    protected override async Task OnInitializedAsync()
    {
        await using var context = await DbFactory.CreateDbContextAsync();
        dataRows = await context.TaxonomicUnits.Take(20).ToListAsync();
        
        // Set the loading state to render the list.
        bLoading = false;
    }
}

```



## 8. Test integration in a console application (optional)



```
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
            // Read the configuration.
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            // Set the connection string.
            _ConnectionString = configuration.GetConnectionString("ConnectionYour_database_test")
            ?? throw new InvalidOperationException("Connection string 'ItisConnection' not found.");
 
            if (string.IsNullOrWhiteSpace(_ConnectionString))
            {
                Console.Error.WriteLine("ConnectionStrings:ItisConnection was not found.");
                return 1;
            }
            // Configure the database context.
            _Context = new DbContextOptionsBuilder<Context_database_test>()
                .UseMySql(_ConnectionString, ServerVersion.AutoDetect(_ConnectionString))
                .Options;

            //----------------------------------------
            // Queries.
            //----------------------------------------

            //-----------------------------------------
            //----------------------------------------
            Console.WriteLine("1. Call a method that returns the model.");

            var roles_1 = await GetRolesQueryAsync("SELECT * FROM Roles ");
            foreach (var role in roles_1)
            {
                Console.WriteLine($"role{role.Name}, {role.Description}");
            }
            Console.WriteLine("---------------------");
            //-----------------------------------------
            //----------------------------------------
            
            Console.WriteLine("2. Make a generic call using a model.");
            var roles_2 = await GetQueryAsync<Role>("SELECT * FROM Roles");
            foreach (var role in roles_2)
            {
                Console.WriteLine($"role{role.Name}, {role.Description}");
            }
            Console.WriteLine("---------------------");

            //----------------------------------------
            //----------------------------------------
             Console.WriteLine("3. Call a method without a model.");
            var roles = await GetRolesQueryAsync("SELECT * FROM Roles ");
        foreach (var role in roles)
        {
            Console.WriteLine($"role{role.Name}, {role.Description}");
        }
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine("The integration test failed:");
            Console.WriteLine(exception.Message);
            Console.Error.WriteLine(exception.Message);

        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey(); // Pause until a key is pressed.
        return (0);
    }


    public static async Task<List<T>> GetQueryAsync<T>(string sqlCommand) where T : class
    {
        ArgumentNullException.ThrowIfNull(_Context);

        await using var db = new Context_database_test(_Context);

        // db.Set<T>() selects db.Roles, db.Users, etc., based on the type T you pass.
        return await db.Set<T>()
            .FromSqlRaw(sqlCommand)
            .ToListAsync();
    }

    public static async Task<List<Role>> GetRolesQueryAsync(string sqlCommand)
    {
        // Quick validation to avoid nullable warnings in .NET 10.
        ArgumentNullException.ThrowIfNull(_Context);

        // Create a fresh DbContext instance for this query and dispose of it when finished.
        await using var db = new Context_database_test(_Context);

        // EF Core opens and closes the connection automatically when ToListAsync() runs.
        return await db.Roles
            .FromSqlRaw(sqlCommand)
            .ToListAsync();
    }

    public static async Task RunQueryNoModelAsync(string sqlCommand)
    {
        ArgumentNullException.ThrowIfNull(_Context);

        await using var db = new Context_database_test(_Context);

        // Open the connection manually because this uses a direct ADO.NET command.
        await db.Database.OpenConnectionAsync();

        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = sqlCommand;

        // Execute the generic read operation.
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            // reader.FieldCount contains the total number of columns in this row.
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);
                object value = reader[i]; // or reader.GetValue(i)

                Console.WriteLine($"{columnName}: {value}");
            }
            Console.WriteLine("--------------------");
        }
    }




}

```
