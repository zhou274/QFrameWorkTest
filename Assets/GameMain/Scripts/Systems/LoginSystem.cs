using QFramework;
using QFramework.Main;
using QFramework.Model;
using UnityEngine;

namespace QFramework.System
{
    public interface ILoginSystem : ISystem
    {
        void Login(string user, string pass);
        void Register(string user, string pass);
    }

    public class LoginSystem : AbstractSystem, ILoginSystem
    {
        protected override void OnInit() { }

        public async void Register(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                this.SendEvent(new LoginFailEvent { Error = "账号或密码为空" });
                return;
            }

            var result = await this.GetSystem<INetworkSystem>().Register(user, pass);

            if (result.Success)
            {
                this.GetModel<ILoginModel>().CurrentPlayer = result.Data;
                this.SendEvent(new LoginSuccessEvent { Result = result.Data });
                Debug.Log($"注册成功 user={user} playerId={result.Data.playerId}");
            }
            else
            {
                this.SendEvent(new LoginFailEvent { Error = result.Error });
            }
        }

        public async void Login(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                this.SendEvent(new LoginFailEvent { Error = "账号或密码为空" });
                return;
            }

            var result = await this.GetSystem<INetworkSystem>().Login(user, pass);

            if (result.Success)
            {
                this.GetModel<ILoginModel>().CurrentPlayer = result.Data;
                this.SendEvent(new LoginSuccessEvent { Result = result.Data });
                Debug.Log($"登录成功 user={user} playerId={result.Data.playerId}");
            }
            else
            {
                this.SendEvent(new LoginFailEvent { Error = result.Error });
            }
        }
    }
}
