using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.BotCore.Interfaces
{
    internal interface ICallbackHandler
    {
        Task HandleCallbackAsync(long chatId, string data);


    }
}
