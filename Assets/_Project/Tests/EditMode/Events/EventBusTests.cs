using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ShadowsOfTheSpire.Core.Events;

namespace ShadowsOfTheSpire.Core.Tests.Events
{
    public class EventBusTests
    {
        private struct TestEvent : IGameEvent
        {
            public readonly int Value;
            public TestEvent(int value) => Value = value;
        }

        private struct OtherEvent : IGameEvent
        {
        }

        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
        }

        [Test]
        public void Subscribe_Publish_InvokesHandlerWithCorrectPayload()
        {
            int received = -1;
            _bus.Subscribe<TestEvent>(evt => received = evt.Value);

            _bus.Publish(new TestEvent(42));

            Assert.AreEqual(42, received);
        }

        [Test]
        public void Publish_NoSubscribers_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _bus.Publish(new TestEvent(1)));
        }

        [Test]
        public void Dispose_ReturnedSubscription_StopsReceivingEvents()
        {
            int calls = 0;
            IDisposable subscription = _bus.Subscribe<TestEvent>(_ => calls++);

            subscription.Dispose();
            _bus.Publish(new TestEvent(1));

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void Unsubscribe_ExplicitMethod_StopsReceivingEvents()
        {
            int calls = 0;
            Action<TestEvent> handler = _ => calls++;
            _bus.Subscribe(handler);

            _bus.Unsubscribe(handler);
            _bus.Publish(new TestEvent(1));

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void Publish_DifferentEventTypes_OnlyMatchingSubscribersInvoked()
        {
            int testEventCalls = 0;
            int otherEventCalls = 0;
            _bus.Subscribe<TestEvent>(_ => testEventCalls++);
            _bus.Subscribe<OtherEvent>(_ => otherEventCalls++);

            _bus.Publish(new TestEvent(1));

            Assert.AreEqual(1, testEventCalls);
            Assert.AreEqual(0, otherEventCalls);
        }

        [Test]
        public void MultipleSubscribersOfSameType_AllInvoked()
        {
            int firstCalls = 0;
            int secondCalls = 0;
            _bus.Subscribe<TestEvent>(_ => firstCalls++);
            _bus.Subscribe<TestEvent>(_ => secondCalls++);

            _bus.Publish(new TestEvent(1));

            Assert.AreEqual(1, firstCalls);
            Assert.AreEqual(1, secondCalls);
        }

        [Test]
        public void SubscribeDuringPublish_DoesNotAffectInFlightDispatch()
        {
            int lateSubscriberCalls = 0;
            _bus.Subscribe<TestEvent>(_ =>
            {
                _bus.Subscribe<TestEvent>(__ => lateSubscriberCalls++);
            });

            _bus.Publish(new TestEvent(1));
            Assert.AreEqual(0, lateSubscriberCalls);

            _bus.Publish(new TestEvent(2));
            Assert.AreEqual(1, lateSubscriberCalls);
        }

        [Test]
        public void UnsubscribeDuringPublish_DoesNotThrowOrSkipOtherHandlers()
        {
            int secondCalls = 0;
            IDisposable firstSubscription = null;
            firstSubscription = _bus.Subscribe<TestEvent>(_ => firstSubscription.Dispose());
            _bus.Subscribe<TestEvent>(_ => secondCalls++);

            Assert.DoesNotThrow(() => _bus.Publish(new TestEvent(1)));
            Assert.AreEqual(1, secondCalls);
        }

        [Test]
        public void SubscriberThrows_OtherSubscribersStillRun()
        {
            int secondCalls = 0;
            _bus.Subscribe<TestEvent>(_ => throw new InvalidOperationException("boom"));
            _bus.Subscribe<TestEvent>(_ => secondCalls++);

            LogAssert.Expect(LogType.Exception, new Regex(".*"));
            _bus.Publish(new TestEvent(1));

            Assert.AreEqual(1, secondCalls);
        }

        [Test]
        public void Clear_RemovesAllSubscriptions()
        {
            int calls = 0;
            _bus.Subscribe<TestEvent>(_ => calls++);

            _bus.Clear();
            _bus.Publish(new TestEvent(1));

            Assert.AreEqual(0, calls);
        }
    }
}
