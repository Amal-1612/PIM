// Testing database connection

using Npgsql;
using t4g3_pim.Data;

DatabaseConnection dbconnection = new DatabaseConnection();

string statement = "INSERT INTO test_table (name) VALUES (@name)";

NpgsqlConnection connection = dbconnection.GetConnection();

using (connection)
{
    NpgsqlCommand command = new(statement, connection);

    command.Parameters.AddWithValue("@name", "testname");

    command.ExecuteNonQuery();
}