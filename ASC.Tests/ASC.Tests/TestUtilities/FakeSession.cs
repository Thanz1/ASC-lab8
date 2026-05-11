using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
namespace ASC.Tests.TestUtilities
{
    public class FakeSession : ISession
    {
        private Dictionary<string, byte[]> sessionFactory = new Dictionary<string, byte[]>();
        public void Set(string key, byte[] value) => sessionFactory[key] = value;
        public bool TryGetValue(string key, out byte[] value) => sessionFactory.TryGetValue(key, out value);
        public void Remove(string key) => sessionFactory.Remove(key);
        public void Clear() => sessionFactory.Clear();
        public bool IsAvailable => true;
        public string Id => Guid.NewGuid().ToString();
        public IEnumerable<string> Keys => sessionFactory.Keys;
        public Task CommitAsync(CancellationToken token = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken token = default) => Task.CompletedTask;
    }
}

