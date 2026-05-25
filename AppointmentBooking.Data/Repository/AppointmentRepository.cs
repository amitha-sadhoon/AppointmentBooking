using AppointmentBooking.Data.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Net.NetworkInformation;
namespace AppointmentBooking.Data.Repository;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly IConfiguration _config;
    private readonly string? _connectionString;
    public AppointmentRepository(IConfiguration config)
    {
        _config = config;
        _connectionString = _config.GetConnectionString("default");
    }
    public async Task AddAppointment(Appointment appointment)
    {
        using IDbConnection connection = new SqlConnection
            (_connectionString);
        string sql = "insert into Appointments (PatientName,Email,AppointmentDate,Reason,Status) values( @PatientName, @Email, @AppointmentDate, @Reason, @Status)";
        await connection.ExecuteAsync(sql, new { appointment.PatientName, appointment.Email, appointment.AppointmentDate, appointment.Reason, appointment.Status }, commandType: CommandType.Text);
    }
    public async Task UpdateAppointment(Appointment appointment)
    {
        using IDbConnection connection = new SqlConnection
            (_connectionString);
        string sql = "update Appointments set PatientName=@PatientName,Email=@Email,AppointmentDate=@AppointmentDate,Reason=@Reason,Status=@Status where Id=@Id";
        await connection.ExecuteAsync(sql, new { appointment.Id,appointment.PatientName, appointment.Email, appointment.AppointmentDate, appointment.Reason, appointment.Status }, commandType: CommandType.Text);
    }

    public async Task<IEnumerable<Appointment>> GetAppointment()
    {
        using IDbConnection connection = new SqlConnection
                 (_connectionString);
        string sql = "select * from Appointments";
        var appontment = await connection.QueryAsync<Appointment>(sql, commandType: CommandType.Text);
        return appontment;
    }

    public async Task<Appointment?> GetAppointmentById(int id)
    {
        using IDbConnection connection = new SqlConnection
                 (_connectionString);
        string sql = "select * from Appointments where id=@id";
        var appontment = await connection.QueryAsync<Appointment>(sql, new { id }, commandType: CommandType.Text);
        return appontment.FirstOrDefault();
    }

    public async Task DeleteAppointment(int id)
    {
        using IDbConnection connection = new SqlConnection
                 (_connectionString);
        string sql = "delete from Appointments where id=@id";
        var appoinment = await connection.QueryAsync<Appointment>(sql, new { id }, commandType: CommandType.Text);

    }
}
