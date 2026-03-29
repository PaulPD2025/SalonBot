using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.Services.Interfaces
{
    internal interface IHttpService
    {

        Task<string> GetAsync(string url);
    }
}
