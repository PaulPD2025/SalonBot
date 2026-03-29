using SalonBot.BotCore.Interfaces;

public class BotUpdateHandler : IBotUpdateHandler
{
    public Task HandleUpdateAsync(object update) => Task.CompletedTask;
}

public class CommandHandler : ICommandHandler
{
    public Task HandleCommandAsync(long chatId, string command) => Task.CompletedTask;
}

public class CallbackHandler : ICallbackHandler
{
    public Task HandleCallbackAsync(long chatId, string data) => Task.CompletedTask;
}

public class StateManager : IStateManager
{
    public Task<string?> GetStateAsync(long userId) => Task.FromResult<string?>(null);
    public Task SetStateAsync(long userId, string state) => Task.CompletedTask;
}

public class MessageBuilder : IMessageBuilder
{
    public string BuildMessage(string key) => $"[stub message: {key}]";
}

public class MenuService : IMenuService
{
    public Task ShowMainMenuAsync(long chatId) => Task.CompletedTask;
}