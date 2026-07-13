using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShadowsOfTheSpire.Core.World;

namespace ShadowsOfTheSpire.Core.Tests.World
{
    public class WorldStateTests
    {
        private WorldState _worldState;

        [SetUp]
        public void SetUp()
        {
            _worldState = new WorldState();
        }

        private readonly struct SettlementId
        {
            public readonly string Value;
            public SettlementId(string value) => Value = value;
        }

        private sealed class SettlementRecord
        {
            public string Name;
        }

        [Test]
        public void GetFlag_Unset_ReturnsProvidedDefault()
        {
            Assert.IsFalse(_worldState.GetFlag("unset"));
            Assert.IsTrue(_worldState.GetFlag("unset", true));
        }

        [Test]
        public void SetFlag_ThenGetFlag_ReturnsSetValue()
        {
            _worldState.SetFlag("met_blacksmith", true);
            Assert.IsTrue(_worldState.GetFlag("met_blacksmith"));
        }

        [Test]
        public void HasFlag_DistinguishesUnsetFromExplicitFalse()
        {
            Assert.IsFalse(_worldState.HasFlag("never_set"));

            _worldState.SetFlag("explicitly_false", false);

            Assert.IsTrue(_worldState.HasFlag("explicitly_false"));
        }

        [Test]
        public void GetCounter_Unset_ReturnsDefault()
        {
            Assert.AreEqual(0, _worldState.GetCounter("reputation"));
            Assert.AreEqual(5, _worldState.GetCounter("reputation", 5));
        }

        [Test]
        public void IncrementCounter_AccumulatesAcrossCalls()
        {
            _worldState.IncrementCounter("reputation");
            _worldState.IncrementCounter("reputation", 3);

            Assert.AreEqual(4, _worldState.GetCounter("reputation"));
        }

        [Test]
        public void RegisterEntry_TryGetEntry_RoundTrips()
        {
            var key = new SettlementId("levindal");
            var record = new SettlementRecord { Name = "Levindal" };

            _worldState.RegisterEntry(key, record);

            bool found = _worldState.TryGetEntry(key, out SettlementRecord result);

            Assert.IsTrue(found);
            Assert.AreEqual("Levindal", result.Name);
        }

        [Test]
        public void GetEntry_MissingKey_ThrowsKeyNotFoundException()
        {
            Assert.Throws<KeyNotFoundException>(() =>
                _worldState.GetEntry<SettlementId, SettlementRecord>(new SettlementId("missing")));
        }

        [Test]
        public void GetAllEntries_ReturnsOnlyEntriesOfRequestedType()
        {
            _worldState.RegisterEntry(new SettlementId("a"), new SettlementRecord { Name = "A" });
            _worldState.RegisterEntry(new SettlementId("b"), new SettlementRecord { Name = "B" });
            _worldState.SetFlag("unrelated", true);

            IReadOnlyCollection<SettlementRecord> all = _worldState.GetAllEntries<SettlementRecord>();

            Assert.AreEqual(2, all.Count);
            CollectionAssert.AreEquivalent(new[] { "A", "B" }, all.Select(r => r.Name));
        }

        [Test]
        public void RegisterEntry_SameValueType_DifferentKeyType_ThrowsInvalidOperationException()
        {
            _worldState.RegisterEntry(new SettlementId("a"), new SettlementRecord { Name = "A" });

            Assert.Throws<InvalidOperationException>(() =>
                _worldState.RegisterEntry("string-key-instead", new SettlementRecord { Name = "B" }));
        }

        [Test]
        public void RemoveEntry_RemovesAndSubsequentGetFails()
        {
            var key = new SettlementId("levindal");
            _worldState.RegisterEntry(key, new SettlementRecord { Name = "Levindal" });

            bool removed = _worldState.RemoveEntry<SettlementId, SettlementRecord>(key);

            Assert.IsTrue(removed);
            Assert.IsFalse(_worldState.TryGetEntry(key, out SettlementRecord _));
        }

        [Test]
        public void Clear_ResetsFlagsCountersAndRegistries()
        {
            _worldState.SetFlag("flag", true);
            _worldState.SetCounter("counter", 5);
            _worldState.RegisterEntry(new SettlementId("a"), new SettlementRecord { Name = "A" });

            _worldState.Clear();

            Assert.IsFalse(_worldState.HasFlag("flag"));
            Assert.AreEqual(0, _worldState.GetCounter("counter"));
            Assert.AreEqual(0, _worldState.GetAllEntries<SettlementRecord>().Count);
        }
    }
}
