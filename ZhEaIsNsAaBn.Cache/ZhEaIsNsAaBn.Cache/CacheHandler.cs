using System;
using System.Collections.Generic;
using System.Text;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    public class CacheHandler<T>
        where T : class, new()
    {
        private readonly AutoMap autoMap;

        public CacheHandler(AutoMap autoMap)
        {
            this.autoMap = autoMap;
        }
        private readonly Dictionary<string, List<T>> _cachedItems = new Dictionary<string, List<T>>();
        private PropertyInfo _primaryKey;
        private readonly object _lockCach = new object();
        public bool HasValue { get; private set; } = false;
        public void PrimaryKey(string propertyName)
        {
            lock (_lockCach)
            {
                ClearCach();
                object TObj = new T();
                List<PropertyInfo> PropertyInfoList = TObj.GetType().GetProperties().ToList();
                _primaryKey = PropertyInfoList.Find(PI => PI.Name == propertyName);

            }
        }
        public async Task Add(T item)
        {
            lock (_lockCach)
            {
                HasValue = true;
                string Key = Convert.ToString(_primaryKey.GetValue(item));
                if (_cachedItems.ContainsKey(Key))
                    _cachedItems[Key].Insert(0, item);
                else
                    _cachedItems.Add(Key, new List<T>() { item });
            }
        }
        public async Task AddRange(IEnumerable<T> List)
        {
            foreach (var item in List)
                Add(item);
        }
        public async Task<List<T>> GetListOfItem(string Key)
        {
            if (HasValue)
                lock (_lockCach)
                {
                    if (_cachedItems.ContainsKey(Key))
                    {

                        return autoMap.AutoMapListEntityToEntity<T, T>(_cachedItems[Key]).ToList();
                    }
                }
            return null;
        }
        public async Task<List<T>> GetListOfItemWithRange(string Key, int From, int To)
        {
            if (HasValue)
                lock (_lockCach)
                {
                    if (_cachedItems.ContainsKey(Key))
                        return autoMap.AutoMapListEntityToEntity<T, T>(_cachedItems[Key].GetRange(From, To)).ToList();
                }
            return null;
        }
        public async Task<List<string>> GetAllKeys()
        {
            if (HasValue)
                lock (_lockCach)
                {
                    return _cachedItems.Keys.ToList();
                }
            return null;
        }
        public async Task<Dictionary<string, List<T>>> GetAllCache()
        {
            if (HasValue)
                lock (_lockCach)
                {
                    Dictionary<string, List<T>> NewCachItems = new Dictionary<string, List<T>>();
                    foreach (var item in _cachedItems)
                    {
                        NewCachItems.Add(item.Key, autoMap.AutoMapListEntityToEntity<T, T>(item.Value).ToList());
                    }
                    return NewCachItems;
                }
            return null;
        }
        public async Task<T> GetLatestValue(string Key)
        {
            if (HasValue)
            {
                lock (_lockCach)
                {
                    if (_cachedItems.ContainsKey(Key))
                        return autoMap.AutoMapEntityToEntity<T, T>(_cachedItems[Key].FirstOrDefault());
                }
            }
            return null;
        }
        public async Task ClearItemValues(string Key)
        {
            if (HasValue)
                lock (_lockCach)
                {
                    if (_cachedItems.ContainsKey(Key))
                        _cachedItems.Remove(Key);
                }
        }
        public async Task ClearCach()
        {
            if (HasValue)
            {
                lock (_lockCach)
                    _cachedItems.Clear();

                HasValue = false;
            }
        }
    }
}
