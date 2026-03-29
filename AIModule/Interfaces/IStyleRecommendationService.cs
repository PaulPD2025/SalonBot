using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.AIModule.Interfaces
{
    internal interface IStyleRecommendationService
    {
        Task<string> GetRecommendationsAsync(object userData);


    }
}
