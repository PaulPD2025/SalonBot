using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.BotCore.Interfaces
{
    internal interface IBotUpdateHandler
    {
        Task HandleUpdateAsync(object update);


    }
}
