using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.Services.Interfaces
{
    internal interface IDateTimeProvider
    {
        DateTime Now { get; }

    }
}
