using System;
using System.Collections.Generic;
using NUnit.Framework;
using VContainer;

namespace Gamebox.Core.Tests
{
    public sealed class GameplaySignalBusTests
    {
        private const string ModuleId = "test-module";
        private const string LevelId = "test-level";

        private IGameplaySignalPublisher _publisher;
        private IGameplaySignalSource _source;

        [SetUp]
        public void SetUp()
        {
            var builder = new ContainerBuilder();
            builder.Register<GameplaySignalBus>(Lifetime.Singleton).AsImplementedInterfaces();
            IObjectResolver container = builder.Build();
            _publisher = container.Resolve<IGameplaySignalPublisher>();
            _source = container.Resolve<IGameplaySignalSource>();
        }

        [TestCase(GameplaySignalKind.LevelStarted)]
        [TestCase(GameplaySignalKind.LevelWon)]
        [TestCase(GameplaySignalKind.ItemFound)]
        [TestCase(GameplaySignalKind.HintUsed)]
        public void Publish_SubscriberReceivesKindModuleAndLevel(GameplaySignalKind kind)
        {
            var received = new List<GameplaySignal>();
            _source.Raised += received.Add;

            _publisher.Publish(new GameplaySignal(kind, ModuleId, LevelId));

            Assert.AreEqual(1, received.Count);
            Assert.AreEqual(kind, received[0].Kind);
            Assert.AreEqual(ModuleId, received[0].ModuleId);
            Assert.AreEqual(LevelId, received[0].LevelId);
        }

        [Test]
        public void Publish_WithNoSubscribers_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _publisher.Publish(new GameplaySignal(GameplaySignalKind.LevelWon, ModuleId, LevelId)));
        }

        [Test]
        public void Publish_EverySubscriberReceives()
        {
            var first = new List<GameplaySignal>();
            var second = new List<GameplaySignal>();
            _source.Raised += first.Add;
            _source.Raised += second.Add;

            _publisher.Publish(new GameplaySignal(GameplaySignalKind.ItemFound, ModuleId, LevelId));

            Assert.AreEqual(1, first.Count);
            Assert.AreEqual(1, second.Count);
        }

        [Test]
        public void Publish_AfterUnsubscribe_IsNotReceived()
        {
            var received = new List<GameplaySignal>();
            Action<GameplaySignal> handler = received.Add;
            _source.Raised += handler;
            _source.Raised -= handler;

            _publisher.Publish(new GameplaySignal(GameplaySignalKind.HintUsed, ModuleId, LevelId));

            Assert.IsEmpty(received);
        }
    }
}
