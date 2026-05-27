using QFramework.Model;
using QFramework.UI;
using QFramework.System;

namespace QFramework.Main
{
    public class GameArchitecture : Architecture<GameArchitecture>
    {
        protected override void Init()
        {
            RegisterModel<IGameConfigModel>(new GameConfigModel());
            RegisterModel<ILoginModel>(new LoginModel());
            RegisterSystem<ILoginSystem>(new LoginSystem());
        }
    }
}
