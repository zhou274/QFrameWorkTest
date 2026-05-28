using System;
using System.Collections.Generic;
using GameMain;
using QFramework;
using UnityEngine;

namespace QFramework.Main
{
    public class ControllerManager : MonoBehaviour, IControllerManager
    {
        private readonly Dictionary<Type, IController> _controllers = new();
        
        private void OnDestroy()
        {
            ClearAllControllers();
        }

        public void Init() { }

        public T RegisterController<T>() where T : Component, IController
        {
            var go = new GameObject(typeof(T).Name);
            go.transform.SetParent(transform);
            var controller = go.AddComponent<T>();
            _controllers[typeof(T)] = controller;
            return controller;
        }

        public void UnRegisterController<T>() where T : IController
        {
            var type = typeof(T);
            if (!_controllers.TryGetValue(type, out _))
            {
                Debug.LogWarning($"[ControllerManager] {type.Name} 未注册，无需注销");
                return;
            }
            _controllers.Remove(type);
        }

        public void UnRegisterAndDestroy<T>() where T : IController
        {
            var type = typeof(T);
            if (!_controllers.TryGetValue(type, out var c))
            {
                Debug.LogWarning($"[ControllerManager] {type.Name} 未注册");
                return;
            }
            _controllers.Remove(type);
            var mb = c as MonoBehaviour;
            if (mb != null)
                Destroy(mb.gameObject);
        }

        public T GetController<T>() where T : class, IController
        {
            if (_controllers.TryGetValue(typeof(T), out var c))
                return c as T;

            Debug.LogWarning($"[ControllerManager] {typeof(T).Name} 未注册");
            return null;
        }

        public void ClearAllControllers()
        {
            foreach (var c in _controllers.Values)
            {
                var mb = c as MonoBehaviour;
                if (mb != null)
                    Destroy(mb.gameObject);
            }
            _controllers.Clear();
        }
    }
}
