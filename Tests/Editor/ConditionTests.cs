using NUnit.Framework;

namespace MyUnityPackage.Interactions.Tests
{
    public class ConditionTests : InteractionTestBase
    {
        [Test]
        public void Condition_DrivesEnterAndExit()
        {
            var condition = Create<TestCondition>();
            TestInteractable interactable = CreateInteractable(trigger: Create<TestTrigger>(), conditions: condition);
            Send(interactable, "Start");

            condition.SetMet(true);
            Assert.AreEqual(1, interactable.Enters);

            condition.SetMet(false);
            Assert.AreEqual(1, interactable.Exits);
        }

        [Test]
        public void InvertedCondition_DrivesEnterAndExit()
        {
            var condition = Create<TestCondition>();
            Set(condition, "shouldBeTrue", false);
            TestInteractable interactable = CreateInteractable(trigger: Create<TestTrigger>(), conditions: condition);
            Send(interactable, "Start");
            interactable.CheckIfAlreadyReady();
            Assert.AreEqual(1, interactable.Enters);

            condition.SetMet(true);
            Assert.AreEqual(1, interactable.Exits);

            condition.SetMet(false);
            Assert.AreEqual(2, interactable.Enters);
        }

        [Test]
        public void InvertedCondition_TurnedOff_DoesNotEnter_ButAllowsTheInteraction()
        {
            var condition = Create<TestCondition>();
            Set(condition, "shouldBeTrue", false);
            condition.SetMet(true);
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(trigger: trigger, conditions: condition);
            Send(interactable, "Start");

            condition.TurnOff();
            Assert.AreEqual(0, interactable.Enters);

            trigger.Interact();
            Assert.AreEqual(1, interactable.Interacts);
        }

        [Test]
        public void NonRequiredConditionLost_KeepsTheEnterEffects_ButBlocksTheInteraction()
        {
            var required = Create<TestCondition>();
            required.requiredForEffects = true;
            var optional = Create<TestCondition>();
            var trigger = Create<TestTrigger>();
            TestInteractable interactable = CreateInteractable(trigger: trigger, conditions: new ACondition[] { required, optional });
            Send(interactable, "Start");
            required.SetMet(true);
            optional.SetMet(true);

            optional.SetMet(false);
            trigger.Interact();

            Assert.AreEqual(1, interactable.Enters);
            Assert.AreEqual(0, interactable.Exits);
            Assert.AreEqual(0, interactable.Interacts);
        }

        [Test]
        public void ConditionRange_DisabledAloneInRange_Exits()
        {
            var handler = Create<RangeHandler>();
            var condition = handler.gameObject.AddComponent<ConditionRange>();
            Set(condition, "rangeHandler", handler);
            Send(condition, "OnEnable");
            TestInteractable interactable = CreateInteractable(trigger: Create<TestTrigger>(), conditions: condition);
            Send(interactable, "Start");
            handler.SetInRange(true);
            Assert.AreEqual(1, interactable.Enters);

            Send(condition, "OnDisable");

            Assert.AreEqual(1, interactable.Exits);
        }
    }
}
