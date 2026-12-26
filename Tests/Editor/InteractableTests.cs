using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MyUnityPackage.Interactions.Tests
{
    public class InteractableTests : InteractionTestBase
    {
        [Test]
        public void Trigger_EnterInteractExit_RunsTheWholeCycle()
        {
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(trigger: trigger);
            Send(interactable, "Start");

            trigger.Enter();
            Assert.AreEqual(1, interactable.Enters);

            trigger.Interact();
            Assert.AreEqual(1, interactable.Interacts);

            End(interactable);
            Assert.AreEqual(1, interactable.Exits);
            Assert.IsTrue(interactable.IsEnabled);
        }

        [Test]
        public void Once_IsDisabledAfterUse_UntilReset()
        {
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(once: true, trigger: trigger);
            Send(interactable, "Start");

            trigger.Interact();
            End(interactable);
            Assert.IsFalse(interactable.IsEnabled);

            interactable.Enable();
            Assert.IsFalse(interactable.IsEnabled);

            interactable.ResetInteractionState();
            interactable.Enable();
            Assert.IsTrue(interactable.IsEnabled);
        }

        [Test]
        public void Once_ExitedByCodeMidInteraction_CannotRunAgain()
        {
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(once: true, trigger: trigger);
            Send(interactable, "Start");

            trigger.Interact();
            interactable.OnExit();
            trigger.Enter();
            trigger.Interact();

            Assert.AreEqual(1, interactable.Interacts);
            Assert.AreEqual(0, interactable.Enters);
        }

        [Test]
        public void OnDisable_MidInteraction_ExitsAndIgnoresTheEnd()
        {
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(trigger: trigger);
            Send(interactable, "Start");
            trigger.Interact();

            Send(interactable, "OnDisable");
            End(interactable);

            Assert.AreEqual(1, interactable.Exits);
            Assert.IsFalse(interactable.IsEnabled);
        }

        [Test]
        public void OnDisable_WithAnExitCallingDisable_ExitsOnce()
        {
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(trigger: trigger);
            Send(interactable, "Start");
            trigger.Enter();
            interactable.Exiting = interactable.Disable;

            Send(interactable, "OnDisable");

            Assert.AreEqual(1, interactable.Exits);
        }

        [Test]
        public void EndInteraction_OnAnInactiveObject_LogsNoError()
        {
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(trigger: trigger);
            Send(interactable, "Start");
            trigger.Interact();

            interactable.gameObject.SetActive(false);
            Send(interactable, "OnDisable");
            interactable.EndNow();

            Assert.AreEqual(1, interactable.Exits);
        }

        [Test]
        public void Enable_BeforeStart_IsAppliedByStart()
        {
            TestInteractable interactable = CreateInteractable(Manual, trigger: Create<TestTrigger>());

            interactable.Enable();
            Send(interactable, "Start");

            Assert.IsTrue(interactable.IsEnabled);
            Assert.AreEqual(1, interactable.Enables);
        }

        [Test]
        public void Disable_BeforeStart_CancelsTheAutomaticActivation()
        {
            TestInteractable interactable = CreateInteractable(OnStart, trigger: Create<TestTrigger>());

            interactable.Disable();
            Send(interactable, "Start");

            Assert.IsFalse(interactable.IsEnabled);
        }

        [Test]
        public void Enable_OnAnInactiveObject_IsAppliedOnReactivation()
        {
            TestInteractable interactable = CreateInteractable(Manual, trigger: Create<TestTrigger>());
            Send(interactable, "Start");
            interactable.gameObject.SetActive(false);
            Send(interactable, "OnDisable");

            interactable.Enable();
            Assert.IsFalse(interactable.IsEnabled);

            interactable.gameObject.SetActive(true);
            Send(interactable, "OnEnable");
            Assert.IsTrue(interactable.IsEnabled);
        }

        [Test]
        public void ConditionLostWhileInactive_BlocksTheInteractionAtOnce()
        {
            var trigger = Create<TestTrigger>();
            var condition = Create<TestCondition>();
            condition.SetMet(true);
            TestInteractable interactable = CreateInteractable(trigger: trigger, conditions: condition);
            Send(interactable, "Start");

            Send(interactable, "OnDisable");
            condition.SetMet(false);
            Send(interactable, "OnEnable");
            trigger.Interact();

            Assert.AreEqual(0, interactable.Interacts);
        }

        [Test]
        public void Once_ArmedAgainDuringItsLastFrame_StaysEnabled()
        {
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(once: true, trigger: trigger);
            Send(interactable, "Start");
            trigger.Interact();
            IEnumerator end = interactable.EndRoutine();
            end.MoveNext();

            interactable.Disable();
            interactable.ResetInteractionState();
            interactable.Enable();
            end.MoveNext();

            Assert.IsTrue(interactable.IsEnabled);
        }

        [Test]
        public void Once_DeactivatedBeforeItsEnd_IsDisabledForGood()
        {
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(once: true, trigger: trigger);
            Send(interactable, "Start");
            trigger.Interact();

            Send(interactable, "OnDisable");

            Assert.AreEqual(1, interactable.Exits);
            Assert.AreEqual(1, interactable.Disables);
        }

        [Test]
        public void Manual_ComesBackAsItWasLeft()
        {
            TestInteractable interactable = CreateInteractable(Manual, trigger: Create<TestTrigger>());
            Send(interactable, "Start");
            interactable.Enable();

            Send(interactable, "OnDisable");
            Send(interactable, "OnEnable");
            Assert.IsTrue(interactable.IsEnabled);

            Send(interactable, "OnDisable");
            interactable.Disable();
            Send(interactable, "OnEnable");
            Assert.IsFalse(interactable.IsEnabled);
        }

        [Test]
        public void WithoutTrigger_EntersBeforeEachInteraction()
        {
            var condition = Create<TestCondition>();
            TestInteractable interactable = CreateInteractable(conditions: condition);
            Send(interactable, "Start");

            condition.SetMet(true);
            End(interactable);

            Assert.AreEqual(2, interactable.Enters);
            Assert.AreEqual(2, interactable.Interacts);
        }

        [Test]
        public void Pointer_OnlyTheLeftButtonInteracts()
        {
            var pointer = Create<InteractionTriggerPointer>();
            TestInteractable interactable = CreateInteractable(trigger: pointer);
            Send(interactable, "Start");

            pointer.OnPointerClick(new PointerEventData(null) { button = PointerEventData.InputButton.Right });
            Assert.AreEqual(0, interactable.Interacts);

            pointer.OnPointerClick(new PointerEventData(null) { button = PointerEventData.InputButton.Left });
            Assert.AreEqual(1, interactable.Interacts);
        }

        [Test]
        public void Zone_ConditionMetWhileThePlayerIsOutside_DoesNotEnter()
        {
            InteractionTriggerZone zone = CreateZone();
            var condition = Create<TestCondition>();
            TestInteractable interactable = CreateInteractable(trigger: zone, conditions: condition);
            Send(interactable, "Start");

            condition.SetMet(true);
            Assert.AreEqual(0, interactable.Enters);

            Send(zone, "OnTriggerEnter", Create<BoxCollider>());
            Assert.AreEqual(1, interactable.Enters);
        }

        [Test]
        public void Zone_ConditionMetWhileThePlayerIsInside_Enters()
        {
            InteractionTriggerZone zone = CreateZone();
            var condition = Create<TestCondition>();
            TestInteractable interactable = CreateInteractable(trigger: zone, conditions: condition);
            Send(interactable, "Start");

            Send(zone, "OnTriggerEnter", Create<BoxCollider>());
            Assert.AreEqual(0, interactable.Enters);

            condition.SetMet(true);
            Assert.AreEqual(1, interactable.Enters);
        }

        [Test]
        public void Zone_PlayerLeavesDuringTheInteraction_DoesNotEnterAgainAtTheEnd()
        {
            InteractionTriggerZone zone = CreateZone();
            var condition = Create<TestCondition>();
            var player = Create<BoxCollider>();
            TestInteractable interactable = CreateInteractable(trigger: zone, conditions: condition);
            Send(interactable, "Start");
            condition.SetMet(true);
            Send(zone, "OnTriggerEnter", player);
            Assert.AreEqual(1, interactable.Interacts);

            int entersBeforeEnd = interactable.Enters;
            Send(zone, "OnTriggerExit", player);
            End(interactable);

            Assert.AreEqual(entersBeforeEnd, interactable.Enters);
        }

        [Test]
        public void Zone_PlayerStaysAfterTheInteraction_EntersAgain()
        {
            InteractionTriggerZone zone = CreateZone();
            TestInteractable interactable = CreateInteractable(trigger: zone);
            Send(interactable, "Start");
            Send(zone, "OnTriggerEnter", Create<BoxCollider>());

            End(interactable);

            Assert.AreEqual(2, interactable.Enters);
            Assert.AreEqual(1, interactable.Interacts);
        }

        private InteractionTriggerZone CreateZone()
        {
            var zone = Create<InteractionTriggerZone>();
            Set(zone, "layerMask", (LayerMask)~0);
            return zone;
        }
    }
}
