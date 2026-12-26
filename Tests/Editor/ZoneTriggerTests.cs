using NUnit.Framework;
using UnityEngine;

namespace MyUnityPackage.Interactions.Tests
{
    public class ZoneTriggerTests : InteractionTestBase
    {
        private InteractionTriggerZone _zone;
        private int _enters;
        private int _exits;
        private int _interacts;

        [SetUp]
        public void SetUp()
        {
            _enters = _exits = _interacts = 0;
            _zone = Create<InteractionTriggerZone>();
            Set(_zone, "layerMask", (LayerMask)~0);
            _zone.onEnter += () => _enters++;
            _zone.onExit += () => _exits++;
            _zone.onInteract += () => _interacts++;
        }

        [Test]
        public void PlayerWithTwoColliders_EntersOnce_AndExitsWithTheLastOne()
        {
            var body = Create<BoxCollider>();
            var feet = Create<BoxCollider>();

            Send(_zone, "OnTriggerEnter", body);
            Send(_zone, "OnTriggerEnter", feet);
            Assert.AreEqual(1, _enters);
            Assert.AreEqual(1, _interacts);

            Send(_zone, "OnTriggerExit", body);
            Assert.AreEqual(0, _exits);

            Send(_zone, "OnTriggerExit", feet);
            Assert.AreEqual(1, _exits);
        }

        [Test]
        public void PlayerTeleportedInOneFrame_Exits()
        {
            var volume = _zone.gameObject.AddComponent<BoxCollider>();
            volume.isTrigger = true;
            Send(_zone, "Awake");
            var body = Create<BoxCollider>();
            Physics.SyncTransforms();
            Send(_zone, "OnTriggerEnter", body);
            Send(_zone, "FixedUpdate");
            Assert.AreEqual(0, _exits);

            body.transform.position = new Vector3(1000f, 0f, 0f);
            Physics.SyncTransforms();
            Send(_zone, "FixedUpdate");

            Assert.AreEqual(1, _exits);
        }

        [Test]
        public void Zone2D_PlayerWithTwoColliders_EntersOnce_AndExitsWithTheLastOne()
        {
            var zone = Create<InteractionTriggerZone2D>();
            Set(zone, "layerMask", (LayerMask)~0);
            int enters = 0;
            int exits = 0;
            zone.onEnter += () => enters++;
            zone.onExit += () => exits++;
            var body = Create<BoxCollider2D>();
            var feet = Create<BoxCollider2D>();

            Send(zone, "OnTriggerEnter2D", body);
            Send(zone, "OnTriggerEnter2D", feet);
            Send(zone, "OnTriggerExit2D", body);
            Assert.AreEqual(1, enters);
            Assert.AreEqual(0, exits);

            Send(zone, "OnTriggerExit2D", feet);
            Assert.AreEqual(1, exits);
        }

        [Test]
        public void PlayerDeactivatedInside_Exits()
        {
            var player = Create<BoxCollider>();
            Send(_zone, "OnTriggerEnter", player);
            Assert.AreEqual(true, _zone.IsPlayerInside);

            player.gameObject.SetActive(false);
            Send(_zone, "FixedUpdate");

            Assert.AreEqual(1, _exits);
            Assert.AreEqual(false, _zone.IsPlayerInside);
        }

        [Test]
        public void PlayerDestroyedInside_Exits()
        {
            var player = Create<BoxCollider>();
            Send(_zone, "OnTriggerEnter", player);

            Object.DestroyImmediate(player.gameObject);
            Send(_zone, "FixedUpdate");

            Assert.AreEqual(1, _exits);
        }

        [Test]
        public void PlayerStillInside_DoesNotExit()
        {
            Send(_zone, "OnTriggerEnter", Create<BoxCollider>());
            Send(_zone, "FixedUpdate");
            Assert.AreEqual(0, _exits);
        }

        [Test]
        public void ObjectDeactivatedThenReactivated_ExitsThenWaitsForPhysics()
        {
            var player = Create<BoxCollider>();
            Send(_zone, "OnTriggerEnter", player);

            _zone.gameObject.SetActive(false);
            Send(_zone, "OnDisable");
            Assert.AreEqual(1, _exits);

            _zone.gameObject.SetActive(true);
            Send(_zone, "OnEnable");
            Assert.AreEqual(1, _enters);

            Send(_zone, "OnTriggerEnter", player);
            Assert.AreEqual(2, _enters);
        }

        // Physics messages also reach a disabled component, and are not sent again when it is enabled
        [Test]
        public void ComponentDisabledThenEnabled_WithThePlayerInside_ExitsThenEnters()
        {
            Send(_zone, "OnTriggerEnter", Create<BoxCollider>());

            _zone.enabled = false;
            Send(_zone, "OnDisable");
            Assert.AreEqual(1, _exits);
            Assert.AreEqual(false, _zone.IsPlayerInside);

            _zone.enabled = true;
            Send(_zone, "OnEnable");
            Assert.AreEqual(2, _enters);
            Assert.AreEqual(true, _zone.IsPlayerInside);
        }

        [Test]
        public void ComponentDisabled_ReportsNothing()
        {
            var player = Create<BoxCollider>();
            _zone.enabled = false;

            Send(_zone, "OnTriggerEnter", player);
            Send(_zone, "OnTriggerExit", player);

            Assert.AreEqual(0, _enters + _interacts + _exits);
        }

        [Test]
        public void EnterDisablingTheZone_DoesNotInteract()
        {
            _zone.onEnter += () =>
            {
                _zone.enabled = false;
                Send(_zone, "OnDisable");
            };

            Send(_zone, "OnTriggerEnter", Create<BoxCollider>());

            Assert.AreEqual(0, _interacts);
        }

        [Test]
        public void ColliderReportedAgainWithoutExit_EntersAgain()
        {
            var player = Create<BoxCollider>();
            Send(_zone, "OnTriggerEnter", player);
            Send(_zone, "OnTriggerEnter", player);
            Assert.AreEqual(2, _interacts);

            Send(_zone, "OnTriggerExit", player);
            Assert.AreEqual(1, _exits);
        }

        [Test]
        public void ColliderOutsideTheLayerMask_IsIgnored()
        {
            Set(_zone, "layerMask", (LayerMask)0);
            Send(_zone, "OnTriggerEnter", Create<BoxCollider>());
            Assert.AreEqual(0, _enters);
        }
    }
}
