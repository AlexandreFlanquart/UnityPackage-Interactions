using NUnit.Framework;
using UnityEngine;
#if MUP_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MyUnityPackage.Interactions.Tests
{
    public class InteractionTriggerInputTests : InteractionTestBase
    {
        private InteractionTriggerInput _input;

        [SetUp]
        public void SetUp() => _input = Create<InteractionTriggerInput>();

        [Test]
        public void WithAZone_InteractsOnlyInside()
        {
            InteractionTriggerZone zone = AddZone();
            var player = Create<BoxCollider>();
            TestInteractable interactable = StartInteractable();

            _input.Interact();
            Assert.AreEqual(0, interactable.Interacts);

            Send(zone, "OnTriggerEnter", player);
            Assert.AreEqual(1, interactable.Enters);
            Assert.AreEqual(0, interactable.Interacts);

            _input.Interact();
            Assert.AreEqual(1, interactable.Interacts);
        }

        [Test]
        public void WithAZone_LeavingWithoutInteracting_Exits()
        {
            InteractionTriggerZone zone = AddZone();
            var player = Create<BoxCollider>();
            TestInteractable interactable = StartInteractable();

            Send(zone, "OnTriggerEnter", player);
            Send(zone, "OnTriggerExit", player);

            Assert.AreEqual(1, interactable.Exits);
            Assert.AreEqual(0, interactable.Interacts);
        }

        [Test]
        public void WithAZone_StayingInside_CanInteractAgain()
        {
            InteractionTriggerZone zone = AddZone();
            TestInteractable interactable = StartInteractable();
            Send(zone, "OnTriggerEnter", Create<BoxCollider>());

            _input.Interact();
            End(interactable);
            Assert.AreEqual(2, interactable.Enters);

            _input.Interact();
            Assert.AreEqual(2, interactable.Interacts);
        }

        [Test]
        public void WithAZone_DisabledThenEnabledInside_ExitsThenEnters()
        {
            InteractionTriggerZone zone = AddZone();
            TestInteractable interactable = StartInteractable();
            Send(zone, "OnTriggerEnter", Create<BoxCollider>());

            _input.enabled = false;
            Send(_input, "OnDisable");
            Assert.AreEqual(1, interactable.Exits);
            Assert.AreEqual(false, _input.IsPlayerInside);

            _input.enabled = true;
            Send(_input, "OnEnable");
            Assert.AreEqual(2, interactable.Enters);
        }

        [Test]
        public void WithoutAZone_TheConditionsDecide()
        {
            var inRange = Create<TestCondition>();
            TestInteractable interactable = StartInteractable(inRange);

            _input.Interact();
            Assert.AreEqual(0, interactable.Interacts);

            inRange.SetMet(true);
            Assert.AreEqual(1, interactable.Enters);

            _input.Interact();
            Assert.AreEqual(1, interactable.Interacts);
        }

        [Test]
        public void Disabled_IgnoresTheButton()
        {
            TestInteractable interactable = StartInteractable();
            _input.enabled = false;

            _input.Interact();

            Assert.AreEqual(0, interactable.Interacts);
        }

#if MUP_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
        [Test]
        public void Action_IsEnabledIfNeeded_AndLeftEnabled()
        {
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionReference reference = null;
            try
            {
                InputAction action = asset.AddActionMap("Player").AddAction("Interact");
                reference = InputActionReference.Create(action);
                Set(_input, "interactAction", reference);

                Send(_input, "OnEnable");
                Assert.IsTrue(action.enabled);

                Send(_input, "OnDisable");
                Assert.IsTrue(action.enabled);
                action.Disable();
            }
            finally
            {
                Object.DestroyImmediate(reference);
                Object.DestroyImmediate(asset);
            }
        }
#endif

        private InteractionTriggerZone AddZone()
        {
            var zone = Create<InteractionTriggerZone>();
            Set(zone, "layerMask", (LayerMask)~0);
            Set(_input, "zone", zone);
            return zone;
        }

        private TestInteractable StartInteractable(params ACondition[] conditions)
        {
            Send(_input, "OnEnable");
            TestInteractable interactable = CreateInteractable(trigger: _input, conditions: conditions);
            Send(interactable, "Start");
            return interactable;
        }
    }
}
