using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.BotCore.Interfaces
{
    internal interface IStateManager
    {
        Task<string?> GetStateAsync(long userId);
        Task SetStateAsync(long userId, string state);


    }
}
