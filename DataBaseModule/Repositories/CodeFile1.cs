using SalonBot.DataBaseModule.Interfaces;

public class UserRepository : IUserRepository { }
public class MasterRepository : IMasterRepository { }
public class ServiceRepository : IServiceRepository { }
public class AIHistoryRepository : IAIHistoryRepository { }

public class DatabaseInitializer : IDatabaseInitializer
{
    public Task InitializeAsync() => Task.CompletedTask;
}