using SalonBot.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBot.Services.Implementations
{
    public class LoggerService : ILoggerService
    {
        public void Log(string message) { }
    }

    public class ConfigService : IConfigService
    {
        public string Get(string key) => "[stub config]";
    }

    public class DateTimeProvider : IDateTimeProvider
    {
        public DateTime Now => DateTime.UtcNow;
    }

    public class HttpService : IHttpService
    {
        public Task<string> GetAsync(string url) =>
            Task.FromResult("[stub http response]");
    }

    public class MemoryCacheService : ICacheService
    {
        private readonly Dictionary<string, object> _cache = new();

        public void Set(string key, object value) => _cache[key] = value;
        public object? Get(string key) => _cache.TryGetValue(key, out var v) ? v : null;
    }
}
