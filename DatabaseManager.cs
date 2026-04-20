using Microsoft.Data.Sqlite;
using System;

namespace EvaluacionOzelot;

public class DatabaseManager
{
    private string connectionString = "Data Source=ozelot_tech.db";

    public DatabaseManager()
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "CREATE TABLE IF NOT EXISTS Productos (ID INTEGER PRIMARY KEY AUTOINCREMENT, Nombre TEXT, Precio REAL, Stock INTEGER);";
            command.ExecuteNonQuery();
        }
    }

    public void Guardar(string n, double p, int s) 
    {
        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Productos (Nombre, Precio, Stock) VALUES ($n, $p, $s)";
            cmd.Parameters.AddWithValue("$n", n);
            cmd.Parameters.AddWithValue("$p", p);
            cmd.Parameters.AddWithValue("$s", s);
            cmd.ExecuteNonQuery();
        }
    }

    public void Listar()
    {
        using (var conn = new SqliteConnection(connectionString))
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Productos";
            using (var reader = cmd.ExecuteReader())
            {
                Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["ID"]} | {reader["Nombre"]} | ${reader["Precio"]} | Stock: {reader["Stock"]}");
                }
            }
        }
    }
}