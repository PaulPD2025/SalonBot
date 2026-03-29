using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.BotCore.Interfaces
{
    internal interface IMenuService
    {
        Task ShowMainMenuAsync(long chatId);


    }
}
