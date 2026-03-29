using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.Services.Interfaces
{
    internal interface ICacheService
    {
        void Set(string key, object value);
        object? Get(string key);


    }
}
