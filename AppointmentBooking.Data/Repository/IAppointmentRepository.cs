using AppointmentBooking.Data.Models;

namespace AppointmentBooking.Data.Repository
{
    public interface IAppointmentRepository
    {
        Task AddAppointment(Appointment appointment);
        Task DeleteAppointment(int id);
        Task<Appointment?> GetAppointmentById(int id);
        Task<IEnumerable<Appointment>> GetAppointment();
        Task UpdateAppointment(Appointment appointment);
    }
}