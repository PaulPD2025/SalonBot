using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.BotCore.Interfaces
{
    internal interface ICommandHandler
    {
        Task HandleCommandAsync(long chatId, string command);


    }
}
