using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.CalendarModule.Interfaces
{
    internal interface ICalendarService
    {
        Task<IEnumerable<DateTime>> GetAvailableDatesAsync();

    }
}
