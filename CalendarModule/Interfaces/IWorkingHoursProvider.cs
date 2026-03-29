using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.CalendarModule.Interfaces
{
    internal interface IWorkingHoursProvider
    {
        (TimeSpan Start, TimeSpan End) GetWorkingHours();

    }
}
