using MyUnityPackage.Toolkit;
using NUnit.Framework;
using UnityEngine;

namespace MyUnityPackage.Interactions.Tests
{
    public class RangeCheckerTests : InteractionTestBase
    {
        private const float Range = 5f;
        private new const int Manual = 1;
        private static readonly Vector3 Far = new Vector3(1000f, 0f, 0f);

        private RangeChecker _checker;
        private Transform _player;

        [SetUp]
        public void SetUp()
        {
            _player = Create<Transform>(Far);
            _checker = Create<RangeChecker>();
            Set(_checker, "player", _player);
            Set(_checker, "checkFrequency", 0f);
            Check();
        }

        [Test]
        public void PlayerMoving_UpdatesTheRange()
        {
            RangeHandler handler = CreateHandler();

            _player.position = Vector3.zero;
            Check();
            Assert.IsTrue(handler.InRange);

            _player.position = Far;
            Check();
            Assert.IsFalse(handler.InRange);
        }

        [Test]
        public void SingleCalculation_DoesNotHideTheMoveFromTheOthers()
        {
            RangeHandler forced = CreateHandler();
            RangeHandler other = CreateHandler();

            _player.position = Vector3.zero;
            _checker.CalculateRange(forced);
            Check();

            Assert.IsTrue(forced.InRange);
            Assert.IsTrue(other.InRange);
        }

        [Test]
        public void CallbackRemovingOtherHandlers_DoesNotBreakTheCheck()
        {
            var handlers = new RangeHandler[4];
            for (int i = 0; i < handlers.Length; i++) handlers[i] = CreateHandler();
            handlers[3].onRangeEnter += () =>
            {
                _checker.RemoveRangeElement(handlers[1]);
                _checker.RemoveRangeElement(handlers[2]);
            };

            _player.position = Vector3.zero;
            Check();

            Assert.IsTrue(handlers[3].InRange);
            Assert.IsTrue(handlers[0].InRange);
        }

        [Test]
        public void RegisterToRangeChecker_BeforeStart_FindsTheChecker()
        {
            Send(_checker, "Awake");
            try
            {
                var handler = Create<RangeHandler>();
                Set(handler, "maxDistance", Range);
                handler.RegisterToRangeChecker();

                _player.position = Vector3.zero;
                Check();
                Assert.IsTrue(handler.InRange);
            }
            finally
            {
                ServiceLocator.RemoveService<RangeChecker>(_checker);
            }
        }

        [Test]
        public void DisabledHandler_StillRegistered_StaysOutOfRange()
        {
            RangeHandler handler = CreateHandler();
            handler.enabled = false;

            _player.position = Vector3.zero;
            Check();

            Assert.IsFalse(handler.InRange);
        }

        [Test]
        public void ManualHandler_EnabledAgainNextToAStillPlayer_IsInRange()
        {
            RangeHandler handler = CreateHandler();
            Set(handler, "rangeCheckerRegisterType", Manual);
            Set(handler, "rangeChecker", _checker);
            handler.enabled = false;
            _player.position = Vector3.zero;
            Check();

            handler.enabled = true;
            Send(handler, "OnEnable");
            Check();

            Assert.IsTrue(handler.InRange);
        }

        [Test]
        public void SetPlayer_UpdatesTheRangesAtOnce()
        {
            RangeHandler handler = CreateHandler();
            var newPlayer = Create<Transform>();

            _checker.SetPlayer(newPlayer);
            Assert.IsTrue(handler.InRange);

            _checker.SetPlayer(_player);
            Assert.IsFalse(handler.InRange);
        }

        [Test]
        public void SetPlayer_Null_PutsEveryoneOutOfRange()
        {
            _player.position = Vector3.zero;
            RangeHandler handler = CreateHandler();
            Assert.IsTrue(handler.InRange);

            _checker.SetPlayer(null);
            Assert.IsFalse(handler.InRange);
        }

        [Test]
        public void DestroyedPlayer_PutsEveryoneOutOfRange()
        {
            _player.position = Vector3.zero;
            RangeHandler handler = CreateHandler();

            Object.DestroyImmediate(_player.gameObject);
            Check();

            Assert.IsFalse(handler.InRange);
        }

        [Test]
        public void InactivePlayer_PutsEveryoneOutOfRange_UntilItIsBackAtTheSamePlace()
        {
            _player.position = Vector3.zero;
            RangeHandler handler = CreateHandler();

            _player.gameObject.SetActive(false);
            Check();
            Assert.IsFalse(handler.InRange);

            _player.gameObject.SetActive(true);
            Check();
            Assert.IsTrue(handler.InRange);
        }

        [Test]
        public void HandlerRegisteredWhileThePlayerIsInactive_IsMeasuredOnceItIsBack()
        {
            _player.position = Vector3.zero;
            Check();

            _player.gameObject.SetActive(false);
            RangeHandler handler = CreateHandler();
            Assert.IsFalse(handler.InRange);

            _player.gameObject.SetActive(true);
            Check();
            Assert.IsTrue(handler.InRange);
        }

        [Test]
        public void ReplacedChecker_IsFoundWhenTheHandlerIsEnabledAgain()
        {
            _player.position = Vector3.zero;
            var handler = Create<RangeHandler>();
            Set(handler, "maxDistance", Range);
            Send(_checker, "Awake");
            Send(handler, "Start");
            Send(handler, "OnDisable");
            Object.DestroyImmediate(_checker.gameObject);

            _checker = Create<RangeChecker>();
            Set(_checker, "player", _player);
            Send(_checker, "Awake");
            try
            {
                Send(handler, "OnEnable");
                Assert.IsTrue(handler.InRange);
            }
            finally
            {
                ServiceLocator.RemoveService<RangeChecker>(_checker);
            }
        }

        [Test]
        public void StopCalculating_FreezesTheRanges_UntilStartCalculating()
        {
            RangeHandler handler = CreateHandler();
            _checker.StopCalculating();
            _player.position = Vector3.zero;
            Check();
            Assert.IsFalse(handler.InRange);

            _checker.StartCalculating();
            Check();
            Assert.IsTrue(handler.InRange);
        }

        private RangeHandler CreateHandler()
        {
            var handler = Create<RangeHandler>();
            Set(handler, "maxDistance", Range);
            _checker.AddRangeElement(handler);
            return handler;
        }

        private void Check() => Send(_checker, "Update");
    }
}
