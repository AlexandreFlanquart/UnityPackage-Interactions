using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MyUnityPackage.Interactions.Tests
{
    /// <summary>Builds the objects under test. Unity messages (Start, OnDisable...) never run in EditMode: tests send them by reflection.</summary>
    public abstract class InteractionTestBase
    {
        protected const int OnStart = 0;
        protected const int Manual = 2;

        private const BindingFlags Declared =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private readonly List<GameObject> _objects = new List<GameObject>();

        [TearDown]
        public void DestroyObjects()
        {
            foreach (GameObject created in _objects) Object.DestroyImmediate(created);
            _objects.Clear();
        }

        protected T Create<T>(Vector3 position = default) where T : Component
        {
            var created = new GameObject(typeof(T).Name);
            created.transform.position = position;
            _objects.Add(created);
            return typeof(T) == typeof(Transform) ? created.GetComponent<T>() : created.AddComponent<T>();
        }

        protected TestInteractable CreateInteractable(int activation = OnStart, bool once = false,
            AInteractionTrigger trigger = null, params ACondition[] conditions)
        {
            var interactable = Create<TestInteractable>();
            Set(interactable, "activationType", activation);
            Set(interactable, "once", once);
            Set(interactable, "interactionTrigger", trigger);
            Set(interactable, "conditions", conditions);
            return interactable;
        }

        protected static void Send(MonoBehaviour target, string message, params object[] args)
        {
            for (Type type = target.GetType(); type != null; type = type.BaseType)
            {
                MethodInfo method = type.GetMethod(message, Declared);
                if (method == null) continue;
                method.Invoke(target, args);
                return;
            }
            Assert.Fail($"{target.GetType().Name} has no {message}()");
        }

        protected static void Set(object target, string field, object value)
        {
            for (Type type = target.GetType(); type != null; type = type.BaseType)
            {
                FieldInfo info = type.GetField(field, Declared);
                if (info == null) continue;
                info.SetValue(target, info.FieldType.IsEnum ? Enum.ToObject(info.FieldType, value) : value);
                return;
            }
            Assert.Fail($"{target.GetType().Name} has no field {field}");
        }

        /// <summary>Plays the end of an interaction to its last step: coroutines do not advance in EditMode.</summary>
        protected static void End(TestInteractable interactable)
        {
            IEnumerator end = interactable.EndRoutine();
            while (end.MoveNext()) { }
        }
    }

    public class TestInteractable : AInteractable
    {
        public int Enters { get; private set; }
        public int Exits { get; private set; }
        public int Interacts { get; private set; }
        public int Enables { get; private set; }
        public bool IsEnabled => isEnable;

        /// <summary>Extra code run on exit, to test reentrant calls</summary>
        public Action Exiting { get; set; }

        protected override void Init()
        {
            onEnterAction += () => Enters++;
            onExitAction += () =>
            {
                Exits++;
                Exiting?.Invoke();
            };
            onInteractAction += () => Interacts++;
            onEnableAction += () => Enables++;
        }

        public IEnumerator EndRoutine() => EndInteractionCoroutine();
        public void EndNow() => EndInteraction();
    }

    public class TestCondition : ACondition
    {
        public void SetMet(bool met)
        {
            isReady = met;
            OnConditionMet(met);
        }

        public void TurnOff() => ResetReadyState();
        protected override bool EvaluateCondition() => isReady;
    }

    /// <summary>Trigger without presence, like a click.</summary>
    public class TestTrigger : AInteractionTrigger
    {
        public override event Action onEnter;
        public override event Action onExit;
        public override event Action onInteract;

        public void Enter() => onEnter?.Invoke();
        public void Exit() => onExit?.Invoke();
        public void Interact() => onInteract?.Invoke();
    }
}
