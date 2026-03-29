
namespace SalonBot.CalendarModule.Interfaces
{
    internal interface IAppointmentService
    {
        Task<bool> CreateAppointmentAsync(long userId, DateTime date, TimeSpan time);




    }
}
