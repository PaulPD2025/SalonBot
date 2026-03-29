using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.AIModule.Interfaces
{
    internal interface IPromptBuilder
    {
        string BuildPrompt(object userData);


    }
}
