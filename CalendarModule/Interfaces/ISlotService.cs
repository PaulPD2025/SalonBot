using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.CalendarModule.Interfaces
{
    internal interface ISlotService
    {
        Task<IEnumerable<TimeSpan>> GetAvailableSlotsAsync(DateTime date);
    }
}
