using QFramework;
using QFramework.Main;

namespace QFramework.Model
{
    public interface ILoginModel : IModel
    {
        LoginResult CurrentPlayer { get; set; }
    }

    public class LoginModel : AbstractModel, ILoginModel
    {
        public LoginResult CurrentPlayer { get; set; }

        protected override void OnInit() { }
    }
}
