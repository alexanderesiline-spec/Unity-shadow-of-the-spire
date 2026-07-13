using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace ShadowsOfTheSpire.Core.World
{
    /// The queryable single source of truth (settlement data, faction states, flags, narrative
    /// progress, economy stocks, weather, population records). This phase only builds the
    /// generic storage primitives; it deliberately knows nothing about settlement/faction
    /// schemas yet, so later phases can register their own typed data without this class
    /// changing.
    public sealed class WorldState
    {
        public static WorldState Instance { get; private set; }

        public static WorldState Initialize()
        {
            Instance = new WorldState();
            return Instance;
        }

        private readonly Dictionary<string, bool> _flags = new Dictionary<string, bool>();
        private readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        // Keyed by TValue's Type; each boxed object is really a Dictionary<TKey, TValue>. Each
        // TValue type is bound to exactly one TKey type for the process lifetime, which is what
        // keeps GetAllEntries<TValue>() unambiguous.
        private readonly Dictionary<Type, object> _registries = new Dictionary<Type, object>();
        private readonly Dictionary<Type, Type> _registryKeyTypes = new Dictionary<Type, Type>();

        // Public constructor: tests build isolated instances instead of sharing static Instance.
        public WorldState()
        {
        }

        public bool GetFlag(string flagId, bool defaultValue = false) =>
            _flags.TryGetValue(flagId, out bool value) ? value : defaultValue;

        public void SetFlag(string flagId, bool value) => _flags[flagId] = value;

        public bool HasFlag(string flagId) => _flags.ContainsKey(flagId);

        public int GetCounter(string counterId, int defaultValue = 0) =>
            _counters.TryGetValue(counterId, out int value) ? value : defaultValue;

        public void SetCounter(string counterId, int value) => _counters[counterId] = value;

        public int IncrementCounter(string counterId, int amount = 1)
        {
            int updated = GetCounter(counterId) + amount;
            _counters[counterId] = updated;
            return updated;
        }

        public void RegisterEntry<TKey, TValue>(TKey key, TValue value)
        {
            Type valueType = typeof(TValue);
            Type keyType = typeof(TKey);

            if (_registryKeyTypes.TryGetValue(valueType, out Type existingKeyType) && existingKeyType != keyType)
            {
                throw new InvalidOperationException(
                    $"{valueType.Name} is already registered with key type {existingKeyType.Name}; " +
                    $"cannot also register it with key type {keyType.Name}.");
            }

            _registryKeyTypes[valueType] = keyType;

            Dictionary<TKey, TValue> table = GetOrCreateTable<TKey, TValue>(valueType);
            table[key] = value;
        }

        public bool TryGetEntry<TKey, TValue>(TKey key, out TValue value)
        {
            if (_registries.TryGetValue(typeof(TValue), out object raw))
            {
                var table = (Dictionary<TKey, TValue>)raw;
                return table.TryGetValue(key, out value);
            }

            value = default;
            return false;
        }

        public TValue GetEntry<TKey, TValue>(TKey key)
        {
            if (TryGetEntry(key, out TValue value)) return value;
            throw new KeyNotFoundException($"No {typeof(TValue).Name} registered for key '{key}'.");
        }

        public IReadOnlyCollection<TValue> GetAllEntries<TValue>()
        {
            if (_registries.TryGetValue(typeof(TValue), out object raw))
            {
                // TKey is erased at this point, so read values through the non-generic
                // IDictionary interface rather than needing TKey here too.
                IEnumerable values = ((IDictionary)raw).Values;
                return values.Cast<TValue>().ToList();
            }

            return Array.Empty<TValue>();
        }

        public bool RemoveEntry<TKey, TValue>(TKey key)
        {
            if (!_registries.TryGetValue(typeof(TValue), out object raw)) return false;
            var table = (Dictionary<TKey, TValue>)raw;
            return table.Remove(key);
        }

        public void Clear()
        {
            _flags.Clear();
            _counters.Clear();
            _registries.Clear();
            _registryKeyTypes.Clear();
        }

        private Dictionary<TKey, TValue> GetOrCreateTable<TKey, TValue>(Type valueType)
        {
            if (_registries.TryGetValue(valueType, out object raw))
                return (Dictionary<TKey, TValue>)raw;

            var table = new Dictionary<TKey, TValue>();
            _registries[valueType] = table;
            return table;
        }
    }
}
