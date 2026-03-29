using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.CalendarModule.Interfaces
{
    internal interface IMasterScheduleRepository
    {
        Task<IEnumerable<DateTime>> GetMasterAvailableDatesAsync(int masterId);


    }
}
