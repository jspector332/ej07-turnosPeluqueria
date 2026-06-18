namespace TurnosPeluqueria_EJ06.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using TurnosPeluqueria_EJ06.Models;


public class BD
{
    private string _connectionString =
        @"Server=localhost;DataBase = TurnosDB;integrated Security = True;TrustServerCertificate=True;";
    public List<Turno> ObtenerTurnos()
    {
        List<Turno> turnos = new List<Turno>();
        using(SqlConnection connection = new SqlConnection(_connectionString)){
            string query = "SELECT * FROM Turnos ORDER BY FechaHora";
            turnos = connection.Query<Turno>(query).ToList();
        }
        return turnos;
    }

    public void AgregarTurno(Turno t)
    {
        string query = "INSERT INTO Turnos (NombreCliente, Servicio, FechaHora, Estado) VALUES (@pNombreC, @pServicio, @pFechaHora, @pEstado)";
        using(SqlConnection connection = new SqlConnection(_connectionString)){
            connection.Execute(query, new {pNombreC = t.NombreCliente, pServicio = t.Servicio, pFechaHora = t.FechaHora, pEstado = "Pendiente"});
        }
    }

    public void CambiarEstado(int id, string nuevoEstado)
    {
        string query = "UPDATE Turnos SET Estado = @nuevoEstado WHERE id = @id";
        using(SqlConnection connection = new SqlConnection(_connectionString)){
            connection.Execute(query, new {nuevoEstado, id});
        }
    }
}