using SalonBot.CalendarModule.Interfaces;

public class CalendarService : ICalendarService
{
    public Task<IEnumerable<DateTime>> GetAvailableDatesAsync() =>
        Task.FromResult<IEnumerable<DateTime>>(new List<DateTime>());
}

public class SlotService : ISlotService
{
    public Task<IEnumerable<TimeSpan>> GetAvailableSlotsAsync(DateTime date) =>
        Task.FromResult<IEnumerable<TimeSpan>>(new List<TimeSpan>());
}

public class WorkingHoursProvider : IWorkingHoursProvider
{
    public (TimeSpan Start, TimeSpan End) GetWorkingHours() =>
        (TimeSpan.FromHours(9), TimeSpan.FromHours(18));
}

public class AppointmentService : IAppointmentService
{
    public Task<bool> CreateAppointmentAsync(long userId, DateTime date, TimeSpan time) =>
        Task.FromResult(true);
}

public class MasterScheduleRepository : IMasterScheduleRepository
{
    public Task<IEnumerable<DateTime>> GetMasterAvailableDatesAsync(int masterId) =>
        Task.FromResult<IEnumerable<DateTime>>(new List<DateTime>());
}

public class AppointmentRepository : IAppointmentRepository
{
    public Task SaveAppointmentAsync(object appointment) => Task.CompletedTask;
}