using System;
using System.Collections.Generic;
using System.Text;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    public class SingleCacheHandler<T>
        where T : class, new()
    {
        private readonly AutoMap autoMap;

        public SingleCacheHandler(AutoMap autoMap)
        {
            this.autoMap = autoMap;
        }
        private Dictionary<string, T> CachedItems = new Dictionary<string, T>();
        private PropertyInfo _PrimaryKey;
        private readonly object LockCach = new object();
        public bool HasValue { get; private set; } = false;

        public void PrimaryKey(string PropertyName)
        {
            object TObj = new T();
            List<PropertyInfo> propertyInfoList = TObj.GetType().GetProperties().ToList();
            _PrimaryKey = propertyInfoList.Find(PI => PI.Name == PropertyName);
        }
        public async Task Add(T item)
        {
            lock (LockCach)
            {
                HasValue = true;
                string Key = Convert.ToString(_PrimaryKey.GetValue(item));
                if (CachedItems.ContainsKey(Key))
                    CachedItems[Key] = item;
                else
                    CachedItems.Add(Key, item);
            }
        }
        public async Task AddRange(IEnumerable<T> List)
        {
            foreach (var item in List)
                Add(item);
        }
        public async Task<List<string>> GetAllKeys()
        {
            if (HasValue)
                lock (LockCach)
                {
                    return CachedItems.Keys.ToList();
                }
            return null;
        }
        public async Task<Dictionary<string, T>> GetAllCache()
        {
            if (HasValue)
                lock (LockCach)
                {
                    Dictionary<string, T> NewCachItems = new Dictionary<string, T>();
                    foreach (var item in CachedItems)
                    {
                        NewCachItems.Add(item.Key, autoMap.AutoMapEntityToEntity<T, T>(item.Value));
                    }
                    return NewCachItems;
                }
            return null;
        }
        public async Task<T> GetItem(string Key)
        {
            if (HasValue)
            {
                lock (LockCach)
                {
                    if (CachedItems.ContainsKey(Key))
                        return autoMap.AutoMapEntityToEntity<T, T>(CachedItems[Key]);
                }
            }
            return null;
        }
        public async Task ClearItemValues(string Key)
        {
            if (HasValue)
                lock (LockCach)
                {
                    if (CachedItems.ContainsKey(Key))
                        CachedItems.Remove(Key);
                }
        }
        public async Task ClearCach()
        {
            if (HasValue)
            {
                lock (LockCach)
                    CachedItems.Clear();

                HasValue = false;
            }
        }
    }
}
