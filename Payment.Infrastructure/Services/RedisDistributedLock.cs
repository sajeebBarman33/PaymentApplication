using Payment.Domain.Interfaces;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Infrastructure.Services
{
    public class RedisDistributedLock : IDistributedLock
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisDistributedLock(IConnectionMultiplexer redis) => _redis = redis;

        public async Task<IAsyncDisposable?> AcquireAsync(string resource, TimeSpan expiry, CancellationToken ct = default)
        {
            var db = _redis.GetDatabase();
            var lockKey = $"lock:{resource}";
            var lockValue = Guid.NewGuid().ToString();

            // SET key value NX EX
            var acquired = await db.StringSetAsync(lockKey, lockValue, expiry, When.NotExists);
            if (!acquired) return null;

            return new RedisLockHandle(db, lockKey, lockValue);
        }

        private sealed class RedisLockHandle : IAsyncDisposable
        {
            private readonly IDatabase _db;
            private readonly string _key;
            private readonly string _value;

            public RedisLockHandle(IDatabase db, string key, string value)
            {
                _db = db;
                _key = key;
                _value = value;
            }

            public async ValueTask DisposeAsync()
            {
                // Safe release (only if we still own the lock)
                var script = @"
                if redis.call('get', KEYS[1]) == ARGV[1] then
                    return redis.call('del', KEYS[1])
                else
                    return 0
                end";
                await _db.ScriptEvaluateAsync(script, new RedisKey[] { _key }, new RedisValue[] { _value });
            }
        }

    }
}
