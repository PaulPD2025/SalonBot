using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.AIModule.Interfaces
{
    internal interface IAIResponseParser
    {
        object Parse(string response);


    }
}
