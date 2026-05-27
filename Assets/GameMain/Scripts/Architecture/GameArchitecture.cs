using QFramework.Model;
using QFramework.System;
using QFramework.Utility;

namespace QFramework.Main
{
    public class GameArchitecture : Architecture<GameArchitecture>
    {
        protected override void Init()
        {
            RegisterUtility<INetworkUtility>(new NetworkUtility());
            RegisterModel<IGameConfigModel>(new GameConfigModel());
            RegisterModel<ILoginModel>(new LoginModel());
            RegisterSystem<INetworkSystem>(new NetworkSystem());
            RegisterSystem<ILoginSystem>(new LoginSystem());
        }
    }
}
