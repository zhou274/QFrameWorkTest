using QFramework;
using QFramework.Main;
using UnityEngine;
using UnityEngine.UI;

namespace QFramework.UI
{
    public class LoginPanelData : UIPanelData { }

    public partial class LoginPanel : UIPanel
    {
        [SerializeField] private InputField usernameInput;
        [SerializeField] private InputField passwordInput;
        [SerializeField] private Button loginBtn;
        [SerializeField] private Button registerBtn;

        private LoginController _controller;

        protected override void OnInit(IUIData uiData = null)
        {
            mData = uiData as LoginPanelData ?? new LoginPanelData();
        }

        protected override void OnOpen(IUIData uiData = null)
        {
            GameRoot.Instance.controllerManager.RegisterController<LoginController>();
            _controller = GameRoot.Instance.controllerManager.GetController<LoginController>().GetComponent<LoginController>();
            _controller.OnLoginSuccessUI += OnSuccessBack;
            _controller.OnLoginFailUI += OnFailBack;
            loginBtn.onClick.AddListener(OnClickLogin);
            registerBtn.onClick.AddListener(OnClickRegister);
        }

        protected override void OnShow() { }
        protected override void OnHide() { }

        protected override void OnClose()
        {
            GameRoot.Instance.controllerManager.UnRegisterController<LoginController>();
            _controller.OnLoginSuccessUI -= OnSuccessBack;
            _controller.OnLoginFailUI -= OnFailBack;
            loginBtn.onClick.RemoveListener(OnClickLogin);
            registerBtn.onClick.RemoveListener(OnClickRegister);
        }

        private void OnClickLogin()
        {
            loginBtn.interactable = false;
            registerBtn.interactable = false;
            _controller.Login(usernameInput.text.Trim(), passwordInput.text.Trim());
        }

        private void OnClickRegister()
        {
            loginBtn.interactable = false;
            registerBtn.interactable = false;
            _controller.Register(usernameInput.text.Trim(), passwordInput.text.Trim());
        }

        private void OnSuccessBack(LoginSuccessEvent result)
        {
            loginBtn.interactable = true;
            registerBtn.interactable = true;
        }

        private void OnFailBack(LoginFailEvent err)
        {
            loginBtn.interactable = true;
            registerBtn.interactable = true;
        }
    }
}
