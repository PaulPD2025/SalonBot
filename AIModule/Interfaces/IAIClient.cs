using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.AIModule.Interfaces
{
    internal interface IAIClient
    {
        Task<string> GenerateAsync(string prompt);


    }
}
