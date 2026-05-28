using System;
using cfg;
using QFramework;
using QFramework.Model;
using QFramework.UI;
using UnityEngine;
using QFramework.System;
using QFramework.Main;

namespace QFramework.Main
{
    public class LoginController : MonoBehaviour, IController
    {
        IArchitecture IBelongToArchitecture.GetArchitecture() => GameArchitecture.Interface;
        public Action<LoginSuccessEvent> OnLoginSuccessUI;
        public Action<LoginFailEvent> OnLoginFailUI;
        private void Start()
        {
            this.RegisterEvent<LoginSuccessEvent>(OnLoginSuccess).UnRegisterWhenDisabled(gameObject);
            this.RegisterEvent<LoginFailEvent>(OnLoginFail).UnRegisterWhenDisabled(gameObject);
        }

        private void OnDestroy()
        {
            this.UnRegisterEvent<LoginSuccessEvent>(OnLoginSuccess);
            this.UnRegisterEvent<LoginFailEvent>(OnLoginFail);
        }
        public void Login(string username, string password)
        {
            this.GetSystem<ILoginSystem>().Login(username,password);
        }

        public void Register(string username, string password)
        {
            this.GetSystem<ILoginSystem>().Register(username, password);
        }

        private void OnLoginSuccess(LoginSuccessEvent result)
        {
            OnLoginSuccessUI?.Invoke(result);
        }

        private void OnLoginFail(LoginFailEvent error)
        {
            OnLoginFailUI?.Invoke(error);
            Debug.Log(error.Error);
        }
        
    }
}
