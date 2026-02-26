using Microsoft.Data.SqlClient;

/*
    This example demonstrates basic database access using ADO.NET.

    Concepts shown:
    - Connecting to SQL Server
    - Parameterized queries
    - Reading data with SqlDataReader
    - Inserting data with ExecuteNonQuery
    - Mapping database rows to C# objects
*/

internal class Program
{
    // Reads employees from the database.
    // Optional parameter allows filtering by active/inactive employees.
    private static void GetEmployees(bool isActive = true)
    {
        var employees = new List<Employee>();

        // Connection string defines:
        // - Server location
        // - Database name
        // - Authentication credentials
        string connectionString =
            "Server=localhost,1433;Database=CompanyDb;User Id=sa;Password=@Admin123;TrustServerCertificate=True;";

        // using ensures connection is automatically closed and disposed
        using SqlConnection conn = new SqlConnection(connectionString);
        conn.Open(); // Opens physical connection to SQL Server

        // Parameterized SQL query
        // @IsActive is a placeholder value
        string sql = "SELECT * FROM Employees WHERE IsActive=@IsActive";

        using SqlCommand cmd = new SqlCommand(sql, conn);

        // Adds value safely (prevents SQL injection)
        cmd.Parameters.AddWithValue("@IsActive", isActive);

        // Executes query and returns a forward-only reader
        using SqlDataReader reader = cmd.ExecuteReader();

        // Loop through returned rows
        while (reader.Read())
        {
            // Access columns by index (based on SELECT order)
            Employee emp = new Employee(
                Id: reader.GetInt32(0),
                Name: reader.GetString(1),
                Salary: reader.GetDecimal(2),
                IsActive: reader.GetBoolean(3)
            );

            employees.Add(emp);
        }

        // Print each employee to console
        employees.ForEach(Console.WriteLine);
    }


    // Inserts a new employee into the database
    private static void InsertEmployee(Employee employee)
    {
        string connectionString =
            "Server=localhost,1433;Database=CompanyDb;User Id=sa;Password=@Admin123;TrustServerCertificate=True;";

        using SqlConnection conn = new SqlConnection(connectionString);
        conn.Open();

        // Insert statement with parameters
        string sql =
            "INSERT INTO Employees(Name, Salary, IsActive) VALUES (@Name, @Salary, @IsActive)";

        using SqlCommand cmd = new SqlCommand(sql, conn);

        // Map C# object properties to SQL parameters
        cmd.Parameters.AddWithValue("@Name", employee.Name);
        cmd.Parameters.AddWithValue("@Salary", employee.Salary);
        cmd.Parameters.AddWithValue("@IsActive", employee.IsActive);

        // Executes INSERT/UPDATE/DELETE
        // Returns number of affected rows (ignored here)
        cmd.ExecuteNonQuery();
    }


    private static void Main(string[] args)
    {
        // 1. Read current employees
        GetEmployees();

        // 2. Create new employee object (not yet in database)
        Employee fakeEmployee = new Employee("Nicholas Lennox", 10000.00m);

        // 3. Insert into database
        InsertEmployee(fakeEmployee);

        // 4. Read again to verify insertion
        GetEmployees();
    }
}


// Record represents immutable data structure
// Default values:
// - IsActive defaults to true
// - Id defaults to 0 (database usually generates real Id)
public record Employee(string Name, decimal Salary, bool IsActive = true, int Id = 0);


// Lightweight projection example (not used here)
// Could be used when selecting fewer columns
public record EmployeeShort(int Id, string Name);