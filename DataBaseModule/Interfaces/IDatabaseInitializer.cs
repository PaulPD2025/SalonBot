using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.DataBaseModule.Interfaces
{
    internal interface IDatabaseInitializer
    {
        Task InitializeAsync();

    }
}
