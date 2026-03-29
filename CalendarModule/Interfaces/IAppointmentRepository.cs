using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.CalendarModule.Interfaces
{
    internal interface IAppointmentRepository
    {

        Task SaveAppointmentAsync(object appointment);


    }
}
